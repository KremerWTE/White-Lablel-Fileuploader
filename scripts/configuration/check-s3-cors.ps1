# S3 CORS Configuration Checker
# Helps verify and configure CORS for the ncvets S3 bucket

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "S3 CORS Configuration Checker" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

$bucketName = "ncvets"
$region = "us-east-1"

Write-Host "Bucket: $bucketName" -ForegroundColor Yellow
Write-Host "Region: $region" -ForegroundColor Yellow
Write-Host ""

# Check if AWS CLI is installed
Write-Host "Checking if AWS CLI is installed..." -ForegroundColor White
$awsInstalled = Get-Command aws -ErrorAction SilentlyContinue

if ($awsInstalled) {
    Write-Host "✅ AWS CLI is installed" -ForegroundColor Green
    Write-Host ""

    # Try to get current CORS configuration
    Write-Host "Attempting to retrieve current CORS configuration..." -ForegroundColor White
    Write-Host ""

    $corsConfig = aws s3api get-bucket-cors --bucket $bucketName --region $region 2>&1

    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Current CORS Configuration:" -ForegroundColor Green
        Write-Host $corsConfig -ForegroundColor Yellow
        Write-Host ""

        # Check if PUT method is allowed
        if ($corsConfig -match '"PUT"') {
            Write-Host "✅ PUT method is allowed (required for direct uploads)" -ForegroundColor Green
        } else {
            Write-Host "❌ PUT method is NOT allowed - CORS update needed!" -ForegroundColor Red
        }

        # Check if localhost is allowed
        if ($corsConfig -match 'localhost') {
            Write-Host "✅ localhost origins are allowed" -ForegroundColor Green
        } else {
            Write-Host "⚠️  localhost origins NOT found - testing may fail" -ForegroundColor Yellow
        }
    } else {
        Write-Host "❌ Could not retrieve CORS configuration" -ForegroundColor Red
        Write-Host "Error: $corsConfig" -ForegroundColor Red
        Write-Host ""
        Write-Host "This could mean:" -ForegroundColor Yellow
        Write-Host "  1. No CORS configuration exists (needs to be set)" -ForegroundColor Yellow
        Write-Host "  2. AWS credentials not configured" -ForegroundColor Yellow
        Write-Host "  3. Insufficient permissions" -ForegroundColor Yellow
    }

    Write-Host ""
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host "To set/update CORS configuration:" -ForegroundColor Cyan
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Run this command:" -ForegroundColor White
    Write-Host "  aws s3api put-bucket-cors --bucket $bucketName --cors-configuration file://cors.json --region $region" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "The cors.json file is ready in this directory." -ForegroundColor Green

} else {
    Write-Host "❌ AWS CLI is NOT installed" -ForegroundColor Red
    Write-Host ""
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host "Option 1: Install AWS CLI" -ForegroundColor Cyan
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Download from: https://aws.amazon.com/cli/" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "After installation, configure credentials:" -ForegroundColor White
    Write-Host "  aws configure" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Then run this command to set CORS:" -ForegroundColor White
    Write-Host "  aws s3api put-bucket-cors --bucket $bucketName --cors-configuration file://cors.json --region $region" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host "Option 2: Use AWS Console (Web)" -ForegroundColor Cyan
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "1. Go to: https://console.aws.amazon.com/s3/" -ForegroundColor White
    Write-Host "2. Click on bucket: $bucketName" -ForegroundColor White
    Write-Host "3. Click 'Permissions' tab" -ForegroundColor White
    Write-Host "4. Scroll to 'Cross-origin resource sharing (CORS)'" -ForegroundColor White
    Write-Host "5. Click 'Edit'" -ForegroundColor White
    Write-Host "6. Paste the contents of cors.json file" -ForegroundColor White
    Write-Host "7. Click 'Save changes'" -ForegroundColor White
    Write-Host ""
}

Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "⚠️  IMPORTANT" -ForegroundColor Yellow
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Without proper CORS configuration, direct S3 uploads will FAIL" -ForegroundColor Red
Write-Host "with browser security errors!" -ForegroundColor Red
Write-Host ""
Write-Host "The error will look like:" -ForegroundColor Yellow
Write-Host '  "Access to XMLHttpRequest at ... has been blocked by CORS policy"' -ForegroundColor Red
Write-Host ""
