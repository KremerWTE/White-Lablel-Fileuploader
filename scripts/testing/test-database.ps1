# Simple Database Connection Test

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "Database Connection Test" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

# Database connection details from appsettings.json
$dbServer = "69.166.143.87"
$dbName = "WTEFileMgr"
$dbUser = "WteFileApp"
$dbPassword = "0neStrongP@ssw0rd###"

Write-Host "Connection Details:" -ForegroundColor Yellow
Write-Host "  Server: $dbServer" -ForegroundColor White
Write-Host "  Database: $dbName" -ForegroundColor White
Write-Host "  Username: $dbUser" -ForegroundColor White
Write-Host ""

# Test 1: Ping the server
Write-Host "[1/4] Testing server connectivity (ping)..." -ForegroundColor Yellow
try {
    $pingResult = Test-Connection -ComputerName $dbServer -Count 2 -Quiet -ErrorAction Stop
    if ($pingResult) {
        Write-Host "      ✅ Server $dbServer is reachable" -ForegroundColor Green
    } else {
        Write-Host "      ❌ Server $dbServer is not responding to ping" -ForegroundColor Red
        Write-Host "      Note: Firewall may block ICMP (ping)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "      ⚠️  Ping test failed: $($_.Exception.Message)" -ForegroundColor Yellow
}
Write-Host ""

# Test 2: Test SQL Server port
Write-Host "[2/4] Testing SQL Server port 1433..." -ForegroundColor Yellow
try {
    $tcpClient = New-Object System.Net.Sockets.TcpClient
    $connect = $tcpClient.BeginConnect($dbServer, 1433, $null, $null)
    $wait = $connect.AsyncWaitHandle.WaitOne(3000, $false)

    if ($wait -and $tcpClient.Connected) {
        Write-Host "      ✅ Port 1433 is open and accessible" -ForegroundColor Green
        $tcpClient.Close()
    } else {
        Write-Host "      ❌ Port 1433 is not accessible" -ForegroundColor Red
        Write-Host "      Possible causes:" -ForegroundColor Yellow
        Write-Host "        - SQL Server not running" -ForegroundColor Yellow
        Write-Host "        - Firewall blocking port 1433" -ForegroundColor Yellow
        Write-Host "        - Server not configured for remote connections" -ForegroundColor Yellow
    }
    $tcpClient.Close()
} catch {
    Write-Host "      ❌ Cannot connect to port 1433: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test 3: Test SQL authentication with sqlcmd
Write-Host "[3/4] Testing SQL Server authentication..." -ForegroundColor Yellow

$sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue

if ($sqlcmd) {
    Write-Host "      Using sqlcmd to test connection..." -ForegroundColor White

    # Build connection string for sqlcmd
    $query = "SELECT @@VERSION AS SQLVersion, DB_NAME() AS DatabaseName, SUSER_NAME() AS LoginName"

    try {
        $result = sqlcmd -S "$dbServer,1433" -U $dbUser -P $dbPassword -d $dbName -Q $query -C -W -h -1 2>&1

        if ($LASTEXITCODE -eq 0) {
            Write-Host "      ✅ Successfully authenticated and connected!" -ForegroundColor Green
            Write-Host "      Database: $dbName" -ForegroundColor Green
            Write-Host ""
            Write-Host "      SQL Server Version:" -ForegroundColor White
            Write-Host $result -ForegroundColor Gray
        } else {
            Write-Host "      ❌ Authentication failed" -ForegroundColor Red
            Write-Host "      Error:" -ForegroundColor Red
            Write-Host $result -ForegroundColor Red
        }
    } catch {
        Write-Host "      ❌ Connection failed: $($_.Exception.Message)" -ForegroundColor Red
    }
} else {
    Write-Host "      ⚠️  sqlcmd not installed" -ForegroundColor Yellow
    Write-Host "      Cannot test database authentication without SQL tools" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "      Install SQL Server Command Line Tools:" -ForegroundColor White
    Write-Host "      https://docs.microsoft.com/en-us/sql/tools/sqlcmd-utility" -ForegroundColor Cyan
}
Write-Host ""

# Test 4: Query database tables
Write-Host "[4/4] Testing database schema..." -ForegroundColor Yellow

if ($sqlcmd -and $LASTEXITCODE -eq 0) {
    Write-Host "      Checking for required tables..." -ForegroundColor White

    $tableQuery = @"
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME
"@

    $tables = sqlcmd -S "$dbServer,1433" -U $dbUser -P $dbPassword -d $dbName -Q $tableQuery -C -W -h -1 2>&1

    if ($LASTEXITCODE -eq 0) {
        Write-Host "      ✅ Database tables found:" -ForegroundColor Green
        $tables -split "`n" | ForEach-Object {
            if ($_.Trim()) {
                Write-Host "         - $($_.Trim())" -ForegroundColor White
            }
        }

        # Check for required tables
        $requiredTables = @('Uploads', 'ClientDomains', 'Admins', 'AdminLoginTokens')
        $foundTables = $tables

        Write-Host ""
        Write-Host "      Checking required tables:" -ForegroundColor White
        foreach ($table in $requiredTables) {
            if ($foundTables -match $table) {
                Write-Host "         ✅ $table" -ForegroundColor Green
            } else {
                Write-Host "         ❌ $table (missing)" -ForegroundColor Red
            }
        }
    }
} else {
    Write-Host "      ⚠️  Skipped (no database connection)" -ForegroundColor Yellow
}
Write-Host ""

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "Test Complete" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

# Summary
if ($LASTEXITCODE -eq 0 -and $sqlcmd) {
    Write-Host "✅ Database connection successful!" -ForegroundColor Green
    Write-Host "   Application can connect to database." -ForegroundColor Green
} else {
    Write-Host "❌ Database connection failed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Action Items:" -ForegroundColor Yellow
    Write-Host "  1. Verify SQL Server is running on $dbServer" -ForegroundColor White
    Write-Host "  2. Check firewall allows port 1433 from this machine" -ForegroundColor White
    Write-Host "  3. Verify SQL Server authentication mode (SQL + Windows)" -ForegroundColor White
    Write-Host "  4. Verify login credentials are correct" -ForegroundColor White
    Write-Host "  5. Test connection from SQL Server Management Studio" -ForegroundColor White
}

Write-Host ""
