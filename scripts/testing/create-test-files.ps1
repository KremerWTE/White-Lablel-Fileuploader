# Test File Creation Script
# Creates test files of various sizes for upload testing

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "WTE File Upload Testing - Test File Creator" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Create test files directory
$testDir = "TestFiles"
if (-not (Test-Path $testDir)) {
    Write-Host "Creating TestFiles directory..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path $testDir | Out-Null
}

Set-Location $testDir

Write-Host "Creating test files..." -ForegroundColor Green
Write-Host ""

# Small file - 1MB
Write-Host "[1/5] Creating 1MB test file..." -ForegroundColor White
fsutil file createnew "test-1mb.pdf" 1048576 | Out-Null
if ($?) {
    Write-Host "      ✅ test-1mb.pdf created (1 MB)" -ForegroundColor Green
} else {
    Write-Host "      ❌ Failed to create test-1mb.pdf" -ForegroundColor Red
}

# Medium file - 10MB
Write-Host "[2/5] Creating 10MB test file..." -ForegroundColor White
fsutil file createnew "test-10mb.pdf" 10485760 | Out-Null
if ($?) {
    Write-Host "      ✅ test-10mb.pdf created (10 MB)" -ForegroundColor Green
} else {
    Write-Host "      ❌ Failed to create test-10mb.pdf" -ForegroundColor Red
}

# Large file - 100MB
Write-Host "[3/5] Creating 100MB test file..." -ForegroundColor White
fsutil file createnew "test-100mb.pdf" 104857600 | Out-Null
if ($?) {
    Write-Host "      ✅ test-100mb.pdf created (100 MB)" -ForegroundColor Green
} else {
    Write-Host "      ❌ Failed to create test-100mb.pdf" -ForegroundColor Red
}

# Very large file - 500MB
Write-Host "[4/5] Creating 500MB test file..." -ForegroundColor White
fsutil file createnew "test-500mb.pdf" 524288000 | Out-Null
if ($?) {
    Write-Host "      ✅ test-500mb.pdf created (500 MB)" -ForegroundColor Green
} else {
    Write-Host "      ❌ Failed to create test-500mb.pdf" -ForegroundColor Red
}

# Invalid file type for testing
Write-Host "[5/5] Creating invalid file type (.exe) for testing..." -ForegroundColor White
fsutil file createnew "test-invalid.exe" 1024 | Out-Null
if ($?) {
    Write-Host "      ✅ test-invalid.exe created (should be rejected)" -ForegroundColor Green
} else {
    Write-Host "      ❌ Failed to create test-invalid.exe" -ForegroundColor Red
}

Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Test files created in: $PWD" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# List created files
Write-Host "Created files:" -ForegroundColor Yellow
Get-ChildItem -File | ForEach-Object {
    $size = "{0:N2}" -f ($_.Length / 1MB)
    Write-Host "  📄 $($_.Name) - $size MB" -ForegroundColor White
}

Write-Host ""
Write-Host "You can now use these files for testing!" -ForegroundColor Green
Write-Host ""

Set-Location ..
