using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using WTEFileUploader.Data;

namespace WTEFileUploader.Services;

public interface ILogReader
{
    Task<LogReadResult> ReadLogsAsync(LogReadOptions options);
    Task<List<string>> GetAvailableLogFilesAsync();
}

public class LogReader : ILogReader
{
    private readonly string _logsDirectory;
    private readonly ILogger<LogReader> _logger;
    private readonly string _connectionString;

    public LogReader(IConfiguration configuration, ILogger<LogReader> logger)
    {
        _logger = logger;
        _logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "logs");
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection not configured");

        if (!Directory.Exists(_logsDirectory))
        {
            _logger.LogWarning("Logs directory does not exist: {LogsDirectory}", _logsDirectory);
            Directory.CreateDirectory(_logsDirectory);
        }
    }

    public async Task<LogReadResult> ReadLogsAsync(LogReadOptions options)
    {
        try
        {
            var allEntries = new List<LogEntry>();

            // Read from database first (most recent logs)
            try
            {
                var dbEntries = await ReadLogsFromDatabaseAsync(options.StartDate, options.EndDate);
                allEntries.AddRange(dbEntries);
                _logger.LogDebug("Read {Count} entries from database", dbEntries.Count);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to read logs from database, falling back to file logs only");
            }

            // Read from log files (historical logs)
            var logFiles = GetLogFilesInDateRange(options.StartDate, options.EndDate);
            foreach (var logFile in logFiles)
            {
                var entries = await ReadLogFileAsync(logFile);
                allEntries.AddRange(entries);
            }

            // Apply filters first
            var filteredEntries = allEntries.AsEnumerable();

            if (!string.IsNullOrEmpty(options.LogLevel) && options.LogLevel != "All")
            {
                filteredEntries = filteredEntries.Where(e =>
                    e.Level.Equals(options.LogLevel, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(options.Category) && options.Category != "All")
            {
                filteredEntries = filteredEntries.Where(e =>
                    e.Category.Equals(options.Category, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(options.SearchTerm))
            {
                filteredEntries = filteredEntries.Where(e =>
                    e.Message.Contains(options.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    e.Properties.Contains(options.SearchTerm, StringComparison.OrdinalIgnoreCase));
            }

            // Sort by timestamp descending (newest first) AFTER filtering
            filteredEntries = filteredEntries.OrderByDescending(e => e.Timestamp);

            var totalCount = filteredEntries.Count();
            var paginatedEntries = filteredEntries
                .Skip((options.Page - 1) * options.PageSize)
                .Take(options.PageSize)
                .ToList();

            return new LogReadResult
            {
                Entries = paginatedEntries,
                TotalCount = totalCount,
                Page = options.Page,
                PageSize = options.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)options.PageSize)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read logs");
            throw;
        }
    }

    public async Task<List<string>> GetAvailableLogFilesAsync()
    {
        try
        {
            if (!Directory.Exists(_logsDirectory))
                return new List<string>();

            var files = Directory.GetFiles(_logsDirectory, "*.log")
                .OrderByDescending(f => File.GetLastWriteTime(f))
                .Select(Path.GetFileName)
                .Where(f => f != null)
                .Cast<string>()
                .ToList();

            return await Task.FromResult(files);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get available log files");
            return new List<string>();
        }
    }

    private List<string> GetLogFilesInDateRange(DateTime? startDate, DateTime? endDate)
    {
        if (!Directory.Exists(_logsDirectory))
            return new List<string>();

        var allLogFiles = Directory.GetFiles(_logsDirectory, "wte-uploader-*.log");

        if (startDate == null && endDate == null)
        {
            // Return all files by default to get current logs
            return allLogFiles
                .OrderByDescending(f => File.GetLastWriteTime(f))
                .ToList();
        }

        // Filter by date range based on filename
        var filteredFiles = new List<string>();
        // Updated pattern to match both wte-uploader-20251111.log and wte-uploader-20251111_001.log
        var datePattern = new Regex(@"wte-uploader-(\d{8})(?:_\d+)?\.log");

        // Normalize dates to date-only for comparison
        var startDateOnly = startDate?.Date;
        var endDateOnly = endDate?.Date;

        foreach (var file in allLogFiles)
        {
            var match = datePattern.Match(Path.GetFileName(file));
            if (match.Success)
            {
                var dateString = match.Groups[1].Value;
                if (DateTime.TryParseExact(dateString, "yyyyMMdd", null,
                    System.Globalization.DateTimeStyles.None, out var fileDate))
                {
                    // Compare dates only (ignore time component)
                    if ((startDateOnly == null || fileDate.Date >= startDateOnly) &&
                        (endDateOnly == null || fileDate.Date <= endDateOnly))
                    {
                        filteredFiles.Add(file);
                    }
                }
            }
        }

        return filteredFiles.OrderByDescending(f => File.GetLastWriteTime(f)).ToList();
    }

    private (string sourceContext, Dictionary<string, string> parsedProps, string category) ParseProperties(string propertiesString, string message)
    {
        var sourceContext = "";
        var parsedProps = new Dictionary<string, string>();
        var category = "General";

        if (string.IsNullOrEmpty(propertiesString))
        {
            category = DetectCategoryFromMessage(message, sourceContext);
            return (sourceContext, parsedProps, category);
        }

        // Parse properties format: {UserEmail="jo***e@acme.com", UserDomain="acme.com", IPAddress="192.168.1.1"}
        // or from XML format for database logs
        try
        {
            if (propertiesString.StartsWith("<"))
            {
                // XML format from database - parse using simple string operations
                var props = propertiesString.Split(new[] { "<property key=\"", "\">" }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < props.Length - 1; i += 2)
                {
                    var key = props[i].Trim();
                    var valueEnd = props[i + 1].IndexOf("</property>");
                    if (valueEnd > 0)
                    {
                        var value = props[i + 1].Substring(0, valueEnd).Trim();
                        if (key == "SourceContext")
                            sourceContext = value;
                        else
                            parsedProps[key] = value;
                    }
                }
            }
            else if (propertiesString.StartsWith("{"))
            {
                // JSON-like format from files: {Key1="Value1", Key2="Value2"}
                var content = propertiesString.Trim('{', '}');
                var regex = new Regex(@"(\w+)=""([^""]+)""");
                var matches = regex.Matches(content);

                foreach (Match match in matches)
                {
                    var key = match.Groups[1].Value;
                    var value = match.Groups[2].Value;

                    if (key == "SourceContext")
                        sourceContext = value;
                    else
                        parsedProps[key] = value;
                }
            }

            // Detect category from SourceContext first, then message
            category = DetectCategoryFromMessage(message, sourceContext);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to parse properties: {Properties}", propertiesString);
        }

        return (sourceContext, parsedProps, category);
    }

    private string DetectCategoryFromMessage(string message, string sourceContext)
    {
        var messageLower = message.ToLowerInvariant();
        var contextLower = sourceContext.ToLowerInvariant();

        // Upload category - ONLY for client upload performance metrics
        // These are the 4 items the user wants to track:
        // 1. Upload start/end timestamps
        // 2. Total upload duration
        // 3. Upload speed (MB/s)
        // 4. Performance warnings
        if (messageLower.Contains("client upload performance") ||
            messageLower.Contains("slow client upload speed") ||
            (messageLower.Contains("size:") && messageLower.Contains("duration:") && messageLower.Contains("speed:") && messageLower.Contains("mb/s")))
        {
            return "Upload";
        }

        // S3 category - for S3 service operations
        if (contextLower.Contains("s3service") ||
            messageLower.Contains("s3 upload") ||
            messageLower.Contains("uploaded file to s3") ||
            messageLower.Contains("generating pre-signed") ||
            messageLower.Contains("presigned"))
        {
            return "S3";
        }

        // Email category
        if (contextLower.Contains("emailservice") ||
            messageLower.Contains("email") ||
            messageLower.Contains("smtp"))
        {
            return "Email";
        }

        // Login category
        if (contextLower.Contains("adminauth") ||
            contextLower.Contains("login") ||
            messageLower.Contains("login") ||
            messageLower.Contains("otp"))
        {
            return "Login";
        }

        // Health category
        if (contextLower.Contains("healthcheck") || messageLower.Contains("health"))
        {
            return "Health";
        }

        // Database category
        if (contextLower.Contains("dbcontext") ||
            contextLower.Contains("database") ||
            messageLower.Contains("database") ||
            messageLower.Contains("sql"))
        {
            return "Database";
        }

        // Download category
        if (messageLower.Contains("download"))
        {
            return "Download";
        }

        return "General";
    }

    private string DetectCategory(string message, string properties)
    {
        var combinedText = $"{message} {properties}".ToLowerInvariant();

        // Upload category
        if (combinedText.Contains("upload") ||
            combinedText.Contains("presigned") ||
            combinedText.Contains("s3 upload") ||
            combinedText.Contains("completeupload"))
            return "Upload";

        // Download category
        if (combinedText.Contains("download") ||
            combinedText.Contains("generating pre-signed download"))
            return "Download";

        // Login/Authentication category
        if (combinedText.Contains("login") ||
            combinedText.Contains("otp") ||
            (combinedText.Contains("admin") && (combinedText.Contains("session") || combinedText.Contains("auth"))))
            return "Login";

        // Email category
        if (combinedText.Contains("email") ||
            combinedText.Contains("smtp") ||
            combinedText.Contains("confirmation") ||
            combinedText.Contains("notification"))
            return "Email";

        // Health check category
        if (combinedText.Contains("health") ||
            combinedText.Contains("healthcheck"))
            return "Health";

        // Database category
        if (combinedText.Contains("database") ||
            combinedText.Contains("dbcontext") ||
            combinedText.Contains("entity framework") ||
            combinedText.Contains("sql"))
            return "Database";

        // S3 category
        if (combinedText.Contains("s3") ||
            combinedText.Contains("aws") ||
            combinedText.Contains("bucket"))
            return "S3";

        return "General";
    }

    private async Task<List<LogEntry>> ReadLogsFromDatabaseAsync(DateTime? startDate, DateTime? endDate)
    {
        var entries = new List<LogEntry>();

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // Check if Logs table exists
            var tableExistsQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Logs'";
            using var checkCmd = new SqlCommand(tableExistsQuery, connection);
            var tableExists = (int)(await checkCmd.ExecuteScalarAsync() ?? 0) > 0;

            if (!tableExists)
            {
                _logger.LogDebug("Logs table does not exist yet, skipping database logs");
                return entries;
            }

            // Build query with date filter
            var query = @"
                SELECT TOP 5000
                    TimeStamp,
                    Level,
                    Message,
                    Properties,
                    Exception
                FROM dbo.Logs
                WHERE 1=1";

            if (startDate.HasValue)
                query += " AND TimeStamp >= @StartDate";
            if (endDate.HasValue)
                query += " AND TimeStamp < @EndDate";

            query += " ORDER BY TimeStamp DESC";

            using var cmd = new SqlCommand(query, connection);
            if (startDate.HasValue)
                cmd.Parameters.AddWithValue("@StartDate", startDate.Value.Date);
            if (endDate.HasValue)
                cmd.Parameters.AddWithValue("@EndDate", endDate.Value.Date.AddDays(1));

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var timestamp = reader.GetDateTime(0);
                var level = reader.IsDBNull(1) ? "INF" : reader.GetString(1);
                var message = reader.IsDBNull(2) ? "" : reader.GetString(2);
                var properties = reader.IsDBNull(3) ? "" : reader.GetString(3);
                var exception = reader.IsDBNull(4) ? "" : reader.GetString(4);

                var fullMessage = message;
                if (!string.IsNullOrEmpty(exception))
                    fullMessage += "\n" + exception;

                // Parse properties to extract SourceContext and other properties
                var (sourceContext, parsedProps, category) = ParseProperties(properties, message);

                entries.Add(new LogEntry
                {
                    Timestamp = timestamp,
                    Level = level,
                    Properties = properties,
                    Message = fullMessage,
                    FullText = $"{timestamp:yyyy-MM-dd HH:mm:ss.fff} [{level}] {properties} {fullMessage}",
                    Category = category,
                    SourceContext = sourceContext,
                    ParsedProperties = parsedProps
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read logs from database");
            // Don't throw - allow file logs to be read
        }

        return entries;
    }

    private async Task<List<LogEntry>> ReadLogFileAsync(string filePath)
    {
        var entries = new List<LogEntry>();

        try
        {
            // Use FileShare.ReadWrite to allow reading while Serilog is writing
            var lines = new List<string>();
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var streamReader = new StreamReader(fileStream))
            {
                string? line;
                while ((line = await streamReader.ReadLineAsync()) != null)
                {
                    lines.Add(line);
                }
            }

            // Serilog format: 2025-11-11 13:45:12.123 +00:00 [INF] {Properties} Message
            var logPattern = new Regex(
                @"^(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3} [+-]\d{2}:\d{2}) \[([A-Z]{3})\] (.+)$",
                RegexOptions.Compiled
            );

            LogEntry? currentEntry = null;

            foreach (var line in lines)
            {
                var match = logPattern.Match(line);
                if (match.Success)
                {
                    // Save previous entry
                    if (currentEntry != null)
                    {
                        entries.Add(currentEntry);
                    }

                    // Parse timestamp
                    var timestampStr = match.Groups[1].Value;
                    DateTime.TryParse(timestampStr, out var timestamp);

                    // Parse level
                    var level = match.Groups[2].Value;

                    // Parse message and properties
                    var remainder = match.Groups[3].Value;
                    var properties = "";
                    var message = remainder;

                    // Extract properties if they exist (format: {key="value", ...} message)
                    if (remainder.StartsWith("{"))
                    {
                        var closingBrace = remainder.IndexOf("}");
                        if (closingBrace > 0)
                        {
                            properties = remainder.Substring(0, closingBrace + 1);
                            message = remainder.Substring(closingBrace + 1).Trim();
                        }
                    }

                    // Parse properties to extract SourceContext and other properties
                    var (sourceContext, parsedProps, category) = ParseProperties(properties, message);

                    currentEntry = new LogEntry
                    {
                        Timestamp = timestamp,
                        Level = level,
                        Properties = properties,
                        Message = message,
                        FullText = line,
                        Category = category,
                        SourceContext = sourceContext,
                        ParsedProperties = parsedProps
                    };
                }
                else if (currentEntry != null)
                {
                    // This is a continuation line (e.g., exception stack trace)
                    currentEntry.Message += "\n" + line;
                    currentEntry.FullText += "\n" + line;
                }
            }

            // Add the last entry
            if (currentEntry != null)
            {
                entries.Add(currentEntry);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read log file: {FilePath}", filePath);
        }

        return entries;
    }
}

public class LogReadOptions
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 100;
    public string LogLevel { get; set; } = "All";
    public string Category { get; set; } = "All";
    public string? SearchTerm { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class LogReadResult
{
    public List<LogEntry> Entries { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Properties { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string FullText { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public string SourceContext { get; set; } = string.Empty;
    public Dictionary<string, string> ParsedProperties { get; set; } = new();

    public string LevelColor => Level switch
    {
        "ERR" => "danger",
        "WRN" => "warning",
        "INF" => "info",
        "DBG" => "secondary",
        _ => "secondary"
    };

    public string LevelIcon => Level switch
    {
        "ERR" => "bi-x-circle-fill",
        "WRN" => "bi-exclamation-triangle-fill",
        "INF" => "bi-info-circle-fill",
        "DBG" => "bi-bug-fill",
        _ => "bi-circle-fill"
    };

    public string CategoryIcon => Category switch
    {
        "Upload" => "bi-cloud-upload",
        "Download" => "bi-cloud-download",
        "Login" => "bi-person-check",
        "Email" => "bi-envelope",
        "Health" => "bi-heart-pulse",
        "Database" => "bi-database",
        "S3" => "bi-cloud",
        _ => "bi-gear"
    };

    // Get short class name from SourceContext (e.g., "WTEFileUploader.Services.S3Service" => "S3Service")
    public string ShortSourceContext => !string.IsNullOrEmpty(SourceContext) && SourceContext.Contains('.')
        ? SourceContext.Split('.').Last()
        : SourceContext;
}
