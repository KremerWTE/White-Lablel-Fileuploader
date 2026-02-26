using Microsoft.EntityFrameworkCore;
using Serilog;
using WTEFileUploader.Config;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// Configure Kestrel for large file uploads (5GB)
builder.Services.Configure<Microsoft.AspNetCore.Server.Kestrel.Core.KestrelServerOptions>(options =>
{
    options.Limits.MaxRequestBodySize = 5368709120; // 5GB
});

// Add services to the container
builder.Services.AddRazorPages();

// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    // Default session timeout: 2 hours (120 minutes)
    // Can be overridden via appsettings.json: Session:IdleTimeoutMinutes
    var timeoutMinutes = 120;
    if (!int.TryParse(builder.Configuration["Session:IdleTimeoutMinutes"], out timeoutMinutes))
    {
        timeoutMinutes = 120;
    }
    options.IdleTimeout = TimeSpan.FromMinutes(timeoutMinutes);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Allow HTTP in dev, HTTPS in prod
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Add memory cache for rate limiting
builder.Services.AddMemoryCache();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<IS3Service, S3Service>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IClientAuthService, ClientAuthService>();
builder.Services.AddSingleton<IRateLimitService, RateLimitService>();
builder.Services.AddScoped<ILogReader, LogReader>();

// Register branding configuration
builder.Services.Configure<BrandingSettings>(builder.Configuration.GetSection("Branding"));

// Register per-domain branding resolver
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IBrandingResolver, BrandingResolver>();

// Register background services
builder.Services.AddHostedService<TokenCleanupService>();

// Add health checks - TEMPORARILY DISABLED FOR DEBUGGING
// builder.Services.AddHealthChecks()
//     .AddDbContextCheck<ApplicationDbContext>("database")
//     .AddCheck("s3-connectivity", () =>
//     {
//         try
//         {
//             // Quick S3 connectivity check
//             // This is a lightweight check - just verifies credentials are configured
//             var awsAccessKey = builder.Configuration["AWS:AccessKey"];
//             var awsSecretKey = builder.Configuration["AWS:SecretKey"];
//             var bucketName = builder.Configuration["AWS:S3:BucketName"];
//
//             if (string.IsNullOrEmpty(awsAccessKey) || string.IsNullOrEmpty(awsSecretKey) || string.IsNullOrEmpty(bucketName))
//             {
//                 return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Degraded(
//                     "S3 configuration incomplete");
//             }
//
//             return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(
//                 "S3 configuration present");
//         }
//         catch (Exception ex)
//         {
//             return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy("S3 check failed", ex);
//         }
//     })
//     .AddCheck("smtp-configuration", () =>
//     {
//         try
//         {
//             // Check SMTP configuration
//             var smtpHost = builder.Configuration["Email:SmtpHost"];
//             var smtpUser = builder.Configuration["Email:SmtpUser"];
//
//             if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUser))
//             {
//                 return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Degraded(
//                     "SMTP configuration incomplete");
//             }
//
//             return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(
//                 "SMTP configuration present");
//         }
//         catch (Exception ex)
//         {
//             return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy("SMTP check failed", ex);
//         }
//     });

// CORS is not needed for this Razor Pages application
// If needed later for API endpoints, configure with specific origins
// builder.Services.AddCors(options =>
// {
//     options.AddDefaultPolicy(policy =>
//     {
//         policy.AllowAnyOrigin()
//               .AllowAnyMethod()
//               .AllowAnyHeader();
//     });
// });

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Security headers
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

    await next();
});

app.UseStaticFiles();

app.UseRouting();

// app.UseCors(); // Removed - not needed for Razor Pages application

// Authentication/Authorization not used - we use session-based auth with OTP
// app.UseAuthentication();
// app.UseAuthorization();

app.UseSession();

app.MapRazorPages();

// Map health check endpoint - TEMPORARILY DISABLED FOR DEBUGGING
// app.MapHealthChecks("/health");

// Global exception handler
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Unhandled exception occurred");

        if (!context.Response.HasStarted)
        {
            context.Response.Redirect("/Error");
        }
    }
});

// Seed white-label client domains (idempotent — safe to run on every startup)
using (var scope = app.Services.CreateScope())
{
    var db     = scope.ServiceProvider.GetRequiredService<WTEFileUploader.Data.ApplicationDbContext>();
    var seederLogger = scope.ServiceProvider.GetRequiredService<ILogger<WTEFileUploader.Data.ApplicationDbContext>>();
    try
    {
        await WTEFileUploader.Data.ClientDomainSeeder.SeedAsync(db, seederLogger);
    }
    catch (Exception ex)
    {
        // Non-fatal — log and continue startup
        seederLogger.LogWarning(ex, "ClientDomainSeeder failed (DB may not be migrated yet) — continuing startup");
    }
}

try
{
    Log.Information("Starting File Upload Portal");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start");
}
finally
{
    Log.CloseAndFlush();
}
