# Configuration Test Script for WTE File Upload Portal
# Tests all external dependencies and configurations

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "WTE File Upload Portal - Configuration Test" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

$testResults = @()

# Load configuration
Write-Host "[1/5] Loading Configuration..." -ForegroundColor Yellow
$configPath = "WTEFileUploader\appsettings.json"
if (Test-Path $configPath) {
    $config = Get-Content $configPath | ConvertFrom-Json
    Write-Host "      ✅ Configuration file loaded" -ForegroundColor Green

    # Extract connection details
    $dbServer = $config.ConnectionStrings.DefaultConnection -match "Server=([^;]+)" | Out-Null; $matches[1]
    $dbName = $config.ConnectionStrings.DefaultConnection -match "Database=([^;]+)" | Out-Null; $matches[1]
    $dbUser = $config.ConnectionStrings.DefaultConnection -match "User Id=([^;]+)" | Out-Null; $matches[1]

    $awsAccessKey = $config.AWS.AccessKey
    $awsBucket = $config.AWS.S3.BucketName
    $awsRegion = $config.AWS.Region

    $smtpHost = $config.Email.SmtpHost
    $smtpPort = $config.Email.SmtpPort
    $smtpUser = $config.Email.SmtpUser

    Write-Host "      Database Server: $dbServer" -ForegroundColor White
    Write-Host "      Database Name: $dbName" -ForegroundColor White
    Write-Host "      S3 Bucket: $awsBucket" -ForegroundColor White
    Write-Host "      SMTP Host: $smtpHost" -ForegroundColor White
} else {
    Write-Host "      ❌ Configuration file not found: $configPath" -ForegroundColor Red
    exit 1
}
Write-Host ""

# Test 1: Network Connectivity to Database Server
Write-Host "[2/5] Testing Database Server Connectivity..." -ForegroundColor Yellow
Write-Host "      Target: $dbServer" -ForegroundColor White

# Test ping
$pingResult = Test-Connection -ComputerName $dbServer -Count 2 -Quiet -ErrorAction SilentlyContinue

if ($pingResult) {
    Write-Host "      ✅ Server is reachable (ping successful)" -ForegroundColor Green
    $testResults += @{Test="DB Ping"; Status="✅ PASS"; Details="Server $dbServer is reachable"}
} else {
    Write-Host "      ⚠️  Server ping failed (may be blocked by firewall)" -ForegroundColor Yellow
    $testResults += @{Test="DB Ping"; Status="⚠️  WARN"; Details="Ping blocked or server down"}
}

# Test SQL Server port (1433)
Write-Host "      Testing SQL Server port 1433..." -ForegroundColor White
$portTest = Test-NetConnection -ComputerName $dbServer -Port 1433 -WarningAction SilentlyContinue -ErrorAction SilentlyContinue

if ($portTest.TcpTestSucceeded) {
    Write-Host "      ✅ SQL Server port 1433 is open" -ForegroundColor Green
    $testResults += @{Test="DB Port"; Status="✅ PASS"; Details="Port 1433 is accessible"}
} else {
    Write-Host "      ❌ SQL Server port 1433 is not accessible" -ForegroundColor Red
    Write-Host "      Possible causes:" -ForegroundColor Yellow
    Write-Host "        - Firewall blocking connection" -ForegroundColor Yellow
    Write-Host "        - SQL Server not running" -ForegroundColor Yellow
    Write-Host "        - SQL Server not configured for remote connections" -ForegroundColor Yellow
    $testResults += @{Test="DB Port"; Status="❌ FAIL"; Details="Port 1433 not accessible"}
}

# Test actual SQL connection (if sqlcmd available)
Write-Host "      Testing SQL Server authentication..." -ForegroundColor White
$sqlcmdTest = Get-Command sqlcmd -ErrorAction SilentlyContinue

if ($sqlcmdTest) {
    Write-Host "      Using sqlcmd to test connection..." -ForegroundColor White
    $sqlResult = sqlcmd -S "$dbServer,1433" -U $dbUser -P "0neStrongP@ssw0rd###" -d $dbName -Q "SELECT DB_NAME() as DatabaseName" -C -W -h -1 2>&1

    if ($LASTEXITCODE -eq 0) {
        Write-Host "      ✅ Successfully connected to database: $dbName" -ForegroundColor Green
        $testResults += @{Test="DB Connection"; Status="✅ PASS"; Details="Connected to $dbName"}
    } else {
        Write-Host "      ❌ Failed to connect to database" -ForegroundColor Red
        Write-Host "      Error: $sqlResult" -ForegroundColor Red
        $testResults += @{Test="DB Connection"; Status="❌ FAIL"; Details="Authentication failed"}
    }
} else {
    Write-Host "      ⚠️  sqlcmd not found - skipping authentication test" -ForegroundColor Yellow
    Write-Host "      Install SQL Server tools to test database connection" -ForegroundColor Yellow
    $testResults += @{Test="DB Connection"; Status="⚠️  SKIP"; Details="sqlcmd not available"}
}
Write-Host ""

# Test 2: AWS S3 Connectivity
Write-Host "[3/5] Testing AWS S3 Connectivity..." -ForegroundColor Yellow
Write-Host "      Bucket: $awsBucket" -ForegroundColor White
Write-Host "      Region: $awsRegion" -ForegroundColor White

# Check if AWS CLI is available
$awsCliTest = Get-Command aws -ErrorAction SilentlyContinue

if ($awsCliTest) {
    Write-Host "      Using AWS CLI to test S3 access..." -ForegroundColor White

    # Set AWS credentials temporarily
    $env:AWS_ACCESS_KEY_ID = $awsAccessKey
    $env:AWS_SECRET_ACCESS_KEY = $config.AWS.SecretKey
    $env:AWS_DEFAULT_REGION = $awsRegion

    $s3Result = aws s3 ls "s3://$awsBucket" --max-items 1 2>&1

    if ($LASTEXITCODE -eq 0) {
        Write-Host "      ✅ Successfully accessed S3 bucket: $awsBucket" -ForegroundColor Green
        $testResults += @{Test="S3 Access"; Status="✅ PASS"; Details="Bucket $awsBucket is accessible"}
    } else {
        Write-Host "      ❌ Failed to access S3 bucket" -ForegroundColor Red
        Write-Host "      Error: $s3Result" -ForegroundColor Red
        $testResults += @{Test="S3 Access"; Status="❌ FAIL"; Details="Bucket access denied"}
    }

    # Test CORS configuration
    Write-Host "      Checking S3 CORS configuration..." -ForegroundColor White
    $corsResult = aws s3api get-bucket-cors --bucket $awsBucket --region $awsRegion 2>&1

    if ($LASTEXITCODE -eq 0) {
        Write-Host "      ✅ CORS configuration exists" -ForegroundColor Green

        # Check if PUT method is allowed
        if ($corsResult -match '"PUT"') {
            Write-Host "      ✅ PUT method allowed (required for uploads)" -ForegroundColor Green
            $testResults += @{Test="S3 CORS"; Status="✅ PASS"; Details="CORS properly configured"}
        } else {
            Write-Host "      ⚠️  PUT method not found in CORS config" -ForegroundColor Yellow
            Write-Host "      Direct uploads may fail!" -ForegroundColor Yellow
            $testResults += @{Test="S3 CORS"; Status="⚠️  WARN"; Details="PUT method not allowed"}
        }
    } else {
        Write-Host "      ❌ No CORS configuration found" -ForegroundColor Red
        Write-Host "      Direct S3 uploads will fail!" -ForegroundColor Red
        $testResults += @{Test="S3 CORS"; Status="❌ FAIL"; Details="CORS not configured"}
    }

    # Clean up environment variables
    Remove-Item Env:\AWS_ACCESS_KEY_ID -ErrorAction SilentlyContinue
    Remove-Item Env:\AWS_SECRET_ACCESS_KEY -ErrorAction SilentlyContinue
    Remove-Item Env:\AWS_DEFAULT_REGION -ErrorAction SilentlyContinue

} else {
    Write-Host "      ⚠️  AWS CLI not found - skipping S3 tests" -ForegroundColor Yellow
    Write-Host "      Install AWS CLI to test S3 connectivity" -ForegroundColor Yellow
    $testResults += @{Test="S3 Access"; Status="⚠️  SKIP"; Details="AWS CLI not available"}
    $testResults += @{Test="S3 CORS"; Status="⚠️  SKIP"; Details="AWS CLI not available"}
}
Write-Host ""

# Test 3: SMTP Connectivity
Write-Host "[4/5] Testing SMTP Connectivity..." -ForegroundColor Yellow
Write-Host "      Host: $smtpHost" -ForegroundColor White
Write-Host "      Port: $smtpPort" -ForegroundColor White

$smtpPortTest = Test-NetConnection -ComputerName $smtpHost -Port $smtpPort -WarningAction SilentlyContinue -ErrorAction SilentlyContinue

if ($smtpPortTest.TcpTestSucceeded) {
    Write-Host "      ✅ SMTP server port $smtpPort is accessible" -ForegroundColor Green
    $testResults += @{Test="SMTP Port"; Status="✅ PASS"; Details="$smtpHost`:$smtpPort is reachable"}
} else {
    Write-Host "      ❌ SMTP server port $smtpPort is not accessible" -ForegroundColor Red
    Write-Host "      Email notifications will fail!" -ForegroundColor Red
    $testResults += @{Test="SMTP Port"; Status="❌ FAIL"; Details="Port $smtpPort not accessible"}
}
Write-Host ""

# Test 4: Application Build
Write-Host "[5/5] Testing Application Build..." -ForegroundColor Yellow
Write-Host "      Building WTEFileUploader project..." -ForegroundColor White

$buildOutput = dotnet build WTEFileUploader\WTEFileUploader.csproj --nologo --verbosity quiet 2>&1
$buildSuccess = $LASTEXITCODE -eq 0

if ($buildSuccess) {
    Write-Host "      ✅ Application builds successfully" -ForegroundColor Green
    $testResults += @{Test="Build"; Status="✅ PASS"; Details="Project compiles without errors"}
} else {
    Write-Host "      ❌ Build failed" -ForegroundColor Red
    Write-Host "      $buildOutput" -ForegroundColor Red
    $testResults += @{Test="Build"; Status="❌ FAIL"; Details="Compilation errors"}
}
Write-Host ""

# Summary Report
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "Test Results Summary" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

$passCount = ($testResults | Where-Object { $_.Status -like "*PASS*" }).Count
$failCount = ($testResults | Where-Object { $_.Status -like "*FAIL*" }).Count
$warnCount = ($testResults | Where-Object { $_.Status -like "*WARN*" }).Count
$skipCount = ($testResults | Where-Object { $_.Status -like "*SKIP*" }).Count

foreach ($result in $testResults) {
    $statusColor = switch -Wildcard ($result.Status) {
        "*PASS*" { "Green" }
        "*FAIL*" { "Red" }
        "*WARN*" { "Yellow" }
        "*SKIP*" { "Gray" }
    }

    Write-Host ("{0,-20} {1,-15} {2}" -f $result.Test, $result.Status, $result.Details) -ForegroundColor $statusColor
}

Write-Host ""
Write-Host "Summary: $passCount passed, $failCount failed, $warnCount warnings, $skipCount skipped" -ForegroundColor White
Write-Host ""

# Overall Status
if ($failCount -eq 0 -and $warnCount -eq 0) {
    Write-Host "✅ All tests passed! System is ready for testing." -ForegroundColor Green
} elseif ($failCount -eq 0) {
    Write-Host "⚠️  Tests passed with warnings. Review warnings above." -ForegroundColor Yellow
} else {
    Write-Host "❌ Some tests failed. Address failures before proceeding." -ForegroundColor Red
}

Write-Host ""
Write-Host "=============================================" -ForegroundColor Cyan

# Recommendations
Write-Host ""
Write-Host "Recommendations:" -ForegroundColor Yellow
Write-Host ""

if (($testResults | Where-Object { $_.Test -eq "DB Port" -and $_.Status -like "*FAIL*" })) {
    Write-Host "• Database Connection Issues:" -ForegroundColor Yellow
    Write-Host "  1. Verify SQL Server is running on $dbServer" -ForegroundColor White
    Write-Host "  2. Check firewall allows port 1433" -ForegroundColor White
    Write-Host "  3. Verify SQL Server configured for remote connections" -ForegroundColor White
    Write-Host "  4. Test from SQL Server Management Studio" -ForegroundColor White
    Write-Host ""
}

if (($testResults | Where-Object { $_.Test -eq "S3 CORS" -and $_.Status -like "*FAIL*" })) {
    Write-Host "• S3 CORS Not Configured:" -ForegroundColor Yellow
    Write-Host "  1. Go to AWS Console: https://console.aws.amazon.com/s3/" -ForegroundColor White
    Write-Host "  2. Select bucket: $awsBucket" -ForegroundColor White
    Write-Host "  3. Permissions → CORS → Edit" -ForegroundColor White
    Write-Host "  4. Paste configuration from cors.json" -ForegroundColor White
    Write-Host ""
}

if (($testResults | Where-Object { $_.Test -eq "SMTP Port" -and $_.Status -like "*FAIL*" })) {
    Write-Host "• SMTP Connection Issues:" -ForegroundColor Yellow
    Write-Host "  1. Verify SMTP credentials in appsettings.json" -ForegroundColor White
    Write-Host "  2. Check firewall allows outbound port $smtpPort" -ForegroundColor White
    Write-Host "  3. Test SMTP credentials with email client" -ForegroundColor White
    Write-Host ""
}

Write-Host ""
