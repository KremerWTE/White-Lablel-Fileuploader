$conn = New-Object System.Data.SqlClient.SqlConnection
$conn.ConnectionString = 'Server=localhost;Database=FileUploader;User=root;Password=YOUR_DB_PASSWORD;'
$conn.Open()

$cmd = $conn.CreateCommand()
$cmd.CommandText = "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ClientDomains') AND name = 'MaxUploadsPerHour') ALTER TABLE dbo.ClientDomains ADD MaxUploadsPerHour int NULL"
$cmd.ExecuteNonQuery() | Out-Null
Write-Host "Column MaxUploadsPerHour added (or already existed)"

$ins = $conn.CreateCommand()
$ins.CommandText = "IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = '20260226200000_AddMaxUploadsPerHourToClientDomains') INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20260226200000_AddMaxUploadsPerHourToClientDomains', '9.0.0')"
$ins.ExecuteNonQuery() | Out-Null
Write-Host "Migration history recorded"

$conn.Close()
Write-Host "Done"
