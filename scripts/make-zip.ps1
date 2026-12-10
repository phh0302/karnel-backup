# =====================================================================
# Karnel Travel Guide - build the final submission ZIP
# Run by double-clicking scripts\make-zip.cmd (or: powershell -ExecutionPolicy Bypass -File scripts\make-zip.ps1)
#
# The ZIP is named <Batch>_<Group>_KarnelTravelGuide.zip and saved next to the project folder.
# Layout inside the ZIP:
#   SourceCode\      the solution, src, Database scripts, scripts, README (no bin, obj, .vs, .git, secrets)
#   Database\        KarnelTravelDB.bak and the SQL scripts
#   Documentation\   Project Report (Word + PDF), all documents, LoginCredentials.txt
#   Screenshots\     pictures of every page
#   FeedbackForm.*   the eProjects Feedback Form, if found in the project folder
# appsettings.local.json (SMTP password), App_Data (saved emails) and *.user files are never copied.
# =====================================================================
$ErrorActionPreference = 'Stop'

$root   = Split-Path -Parent $PSScriptRoot          # project folder (parent of scripts\)
$outDir = Split-Path -Parent $root                  # the ZIP goes next to the project folder
$bak    = 'C:\KarnelBackup\KarnelTravelDB.bak'      # written by Database\03_backup_database.sql

function Step($text) { Write-Host "`n== $text" -ForegroundColor Cyan }
function Fail($text) { Write-Host "`nERROR: $text" -ForegroundColor Red; Read-Host 'Press Enter to close'; exit 1 }

# ---- 1. ZIP name from Batch and Group ----
Step 'ZIP name'
$batch = (Read-Host 'Batch (for example T1.2408.M1)').Trim()
$group = (Read-Host 'Group (for example Group3)').Trim()
if (-not $batch -or -not $group) { Fail 'Batch and Group are both needed for the ZIP name.' }
$bad = [IO.Path]::GetInvalidFileNameChars()
$batch = -join ($batch.ToCharArray() | Where-Object { $bad -notcontains $_ })
$group = -join ($group.ToCharArray() | Where-Object { $bad -notcontains $_ })
$name    = "${batch}_${group}_KarnelTravelGuide"
$zipPath = Join-Path $outDir "$name.zip"
Write-Host "ZIP: $zipPath"

# ---- 2. Things that must exist ----
Step 'Checking files'
if (-not (Test-Path $bak)) {
    $local = Join-Path $root 'Database\KarnelTravelDB.bak'
    if (Test-Path $local) { $bak = $local } else { Fail "Database backup not found at $bak. Run Database\03_backup_database.sql in SSMS first." }
}
Write-Host ("Database backup: {0} ({1:N1} MB, {2})" -f $bak, ((Get-Item $bak).Length / 1MB), (Get-Item $bak).LastWriteTime)
foreach ($f in 'Docs\Reports\Project_Report.pdf', 'Docs\Reports\Project_Report.docx', 'KarnelTravelGuide.sln', 'Screenshots') {
    if (-not (Test-Path (Join-Path $root $f))) { Fail "$f is missing." }
}
$feedback = Get-ChildItem -Path $root -Recurse -File -Include 'FeedbackForm*', 'Feedback_Form*', 'Feedback Form*' -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -notmatch '\\(bin|obj|\.git|node_modules)\\' } | Select-Object -First 1
if ($feedback) { Write-Host "Feedback Form: $($feedback.FullName)" }
else { Write-Host 'Feedback Form not found (name it FeedbackForm.doc / .docx / .pdf and put it in the project folder). The ZIP is made without it.' -ForegroundColor Yellow }

# ---- 3. Copy into a clean staging folder ----
Step 'Copying'
$stage = Join-Path $env:TEMP "KarnelZip\$name"
if (Test-Path (Split-Path $stage)) { Remove-Item (Split-Path $stage) -Recurse -Force }
New-Item -ItemType Directory -Path $stage | Out-Null

function Copy-Tree($from, $to, [string[]]$skipDirs = @(), [string[]]$skipFiles = @()) {
    $rcArgs = @($from, $to, '/E', '/NFL', '/NDL', '/NJH', '/NJS', '/NP', '/R:1', '/W:1')
    if ($skipDirs.Count)  { $rcArgs += '/XD'; $rcArgs += $skipDirs }
    if ($skipFiles.Count) { $rcArgs += '/XF'; $rcArgs += $skipFiles }
    & robocopy @rcArgs | Out-Null
    if ($LASTEXITCODE -ge 8) { Fail "Copy failed: $from (robocopy code $LASTEXITCODE)" }
}

$noDirs  = @('.git', '.vs', '.vscode', '.idea', 'bin', 'obj', 'publish', 'node_modules', 'App_Data', 'TestResults', '.qa-tmp')
$noFiles = @('appsettings.local.json', '*.local.json', '*.user', '*.suo', '*.rsuser', '*.bak', '*.zip', '*.patch', '*.bundle', 'Thumbs.db', '.DS_Store')

# SourceCode: everything that is needed to build and run, without documents and pictures
Copy-Tree $root (Join-Path $stage 'SourceCode') ($noDirs + @((Join-Path $root 'Docs'), (Join-Path $root 'Screenshots'))) $noFiles
# Database: the backup and the scripts
Copy-Tree (Join-Path $root 'Database') (Join-Path $stage 'Database') @() @('*.bak')
Copy-Item $bak (Join-Path $stage 'Database\KarnelTravelDB.bak')
# Documentation: Project Report first, then every document
Copy-Tree (Join-Path $root 'Docs') (Join-Path $stage 'Documentation') @() $noFiles
Copy-Item (Join-Path $root 'Docs\Reports\Project_Report.pdf')  (Join-Path $stage 'Documentation\Project_Report.pdf')
Copy-Item (Join-Path $root 'Docs\Reports\Project_Report.docx') (Join-Path $stage 'Documentation\Project_Report.docx')
@"
Karnel Travel Guide - login credentials
=======================================
Website         http://www.karneltravelguide.com  (or http://localhost:5080)
Admin page      /Admin
Admin username  admin
Admin password  Admin@123
Database        KarnelTravelDB on SQL Server (default: (localdb)\MSSQLLocalDB), Windows authentication

Restore the database: Database\03_backup_database.sql (RESTORE part) or let the site create it on first run.
Full steps: Documentation\Reports\Setup_Guide.md
"@ | Set-Content -Encoding UTF8 (Join-Path $stage 'Documentation\LoginCredentials.txt')
# Screenshots and the Feedback Form
Copy-Tree (Join-Path $root 'Screenshots') (Join-Path $stage 'Screenshots')
if ($feedback) { Copy-Item $feedback.FullName (Join-Path $stage $feedback.Name) }

# ---- 4. Safety checks: no secrets, no build output ----
Step 'Checking the copy'
$leaks = Get-ChildItem $stage -Recurse -File | Where-Object {
    $_.Name -like '*.local.json' -or $_.Name -like '*.user' -or $_.FullName -match '\\(bin|obj|\.vs|\.git|App_Data)\\' }
if ($leaks) { Fail ("These files must not be in the ZIP:`n" + ($leaks.FullName -join "`n")) }
$settings = Get-Content (Join-Path $stage 'SourceCode\src\KarnelTravelGuide\appsettings.json') -Raw | ConvertFrom-Json
if ($settings.Email.Password) { Fail 'appsettings.json contains an email password. Move it to appsettings.local.json first.' }
$count = (Get-ChildItem $stage -Recurse -File).Count
Write-Host "OK: $count files, no secrets, no bin/obj/.vs/.git."

# ---- 5. Make the ZIP ----
Step 'Making the ZIP'
if (Test-Path $zipPath) {
    $answer = Read-Host "$zipPath already exists. Replace it? (y/n)"
    if ($answer -notmatch '^[yY]') { Fail 'Stopped; the old ZIP was kept.' }
    Remove-Item $zipPath -Force
}
Compress-Archive -Path $stage -DestinationPath $zipPath -CompressionLevel Optimal
Remove-Item (Split-Path $stage) -Recurse -Force
Write-Host ("`nDone: {0} ({1:N1} MB)" -f $zipPath, ((Get-Item $zipPath).Length / 1MB)) -ForegroundColor Green
Write-Host 'Next: unzip it on another PC, follow Documentation\Reports\Setup_Guide.md and check that the site runs.'
Read-Host 'Press Enter to close'
