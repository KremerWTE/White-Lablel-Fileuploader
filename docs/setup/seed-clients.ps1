$conn = New-Object System.Data.SqlClient.SqlConnection
$conn.ConnectionString = 'Server=localhost;Database=FileUploader;User=root;Password=YOUR_DB_PASSWORD;'
$conn.Open()

$clients = @(
  [PSCustomObject]@{ Domain='hipaadocs.com';           Company='HIPAADocs';              Portal='HIPAADocs Secure Document Portal';    Support='support@hipaadocs.com';           Notify='uploads@hipaadocs.com';        Exts='.pdf,.docx,.doc,.jpg,.jpeg,.png,.tiff';          Mb=$null; Notes='HIPAA-compliant medical document submission. Strict extension list enforced.' },
  [PSCustomObject]@{ Domain='hiredtechs.com';          Company='HiredTechs';             Portal='HiredTechs Candidate Portal';         Support='support@hiredtechs.com';          Notify='recruiting@hiredtechs.com';    Exts='.pdf,.docx,.doc,.xlsx,.zip';                     Mb=50;    Notes='Tech staffing firm: resumes, contracts, onboarding docs, coding assessments.' },
  [PSCustomObject]@{ Domain='dashboardasaservice.com'; Company='Dashboard as a Service'; Portal='DaaS File Upload Portal';            Support='support@dashboardasaservice.com'; Notify='data@dashboardasaservice.com'; Exts='.csv,.xlsx,.xls,.pdf,.json,.zip';                Mb=500;   Notes='SaaS analytics platform: clients upload raw data exports for dashboard ingestion.' },
  [PSCustomObject]@{ Domain='prop-trax.com';           Company='Prop-Trax';              Portal='Prop-Trax Document Submission';       Support='support@prop-trax.com';           Notify='documents@prop-trax.com';      Exts='.pdf,.docx,.doc,.xlsx,.jpg,.jpeg,.png,.zip';     Mb=200;   Notes='Property management platform: deeds, lease agreements, inspection photos.' },
  [PSCustomObject]@{ Domain='moblz.com';               Company='Moblz';                  Portal='Moblz Upload Portal';                 Support='support@moblz.com';               Notify='files@moblz.com';              Exts=$null;                                            Mb=$null; Notes='Mobile technology company. Using global extension and size defaults.' },
  [PSCustomObject]@{ Domain='legacysafe.com';          Company='LegacySafe';             Portal='LegacySafe Secure Document Vault';    Support='support@legacysafe.com';          Notify='vault@legacysafe.com';         Exts='.pdf,.docx,.doc,.jpg,.jpeg,.png,.mp4,.mov,.zip'; Mb=2048;  Notes='Digital legacy and estate planning: wills, trusts, personal messages, photo/video memories.' },
  [PSCustomObject]@{ Domain='rbc.com';                 Company='RBC';                    Portal='RBC Secure Document Upload';          Support='support@rbc.com';                 Notify='docreview@rbc.com';            Exts='.pdf,.docx,.doc,.xlsx,.jpg,.jpeg,.png';          Mb=100;   Notes='Financial institution client. Regulatory document submissions.' }
)

$sql = @"
INSERT INTO ClientDomains
  (DomainID, DomainName, FirstSeenDate, TotalUploads, IsActive,
   BrandingCompanyName, BrandingPortalName, BrandingLogoAlt, BrandingSupportEmail,
   NotificationEmail, AllowedExtensions, MaxFileSizeMb, Notes)
VALUES
  (NEWID(), @d, GETUTCDATE(), 0, 1,
   @co, @po, @co, @su,
   @no, @ex, @mb, @nt)
"@

$inserted = 0
$skipped  = 0

foreach ($c in $clients) {
    $check = $conn.CreateCommand()
    $check.CommandText = 'SELECT COUNT(1) FROM ClientDomains WHERE DomainName=@d'
    $check.Parameters.AddWithValue('@d', $c.Domain) | Out-Null
    $exists = [int]$check.ExecuteScalar()

    if ($exists -gt 0) {
        Write-Host "  Skipped (exists) : $($c.Domain)"
        $skipped++
        continue
    }

    $exVal = if ($c.Exts) { [object]$c.Exts } else { [DBNull]::Value }
    $mbVal = if ($null -ne $c.Mb) { [object]$c.Mb } else { [DBNull]::Value }

    $ins = $conn.CreateCommand()
    $ins.CommandText = $sql
    $ins.Parameters.AddWithValue('@d',  $c.Domain)  | Out-Null
    $ins.Parameters.AddWithValue('@co', $c.Company) | Out-Null
    $ins.Parameters.AddWithValue('@po', $c.Portal)  | Out-Null
    $ins.Parameters.AddWithValue('@su', $c.Support) | Out-Null
    $ins.Parameters.AddWithValue('@no', $c.Notify)  | Out-Null
    $ins.Parameters.AddWithValue('@ex', $exVal)     | Out-Null
    $ins.Parameters.AddWithValue('@mb', $mbVal)     | Out-Null
    $ins.Parameters.AddWithValue('@nt', $c.Notes)   | Out-Null
    $ins.ExecuteNonQuery() | Out-Null

    Write-Host "  Seeded  : $($c.Domain) ($($c.Company))"
    $inserted++
}

$conn.Close()
Write-Host ""
Write-Host "Done. Inserted: $inserted  |  Skipped (already existed): $skipped"
