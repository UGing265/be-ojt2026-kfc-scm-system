param (
    [string]$Server = "localhost",
    [string]$User = "sa",
    [string]$Password = "12345"
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$SampleFolder = Join-Path $ScriptDir "Samples"
$FlagFile = Join-Path $SampleFolder "samples_loaded.flag"

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "STARTING SAMPLE DATA LOAD" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan

# Check if samples loaded based on flag file
if (Test-Path $FlagFile) {
    Write-Host "[+] Sample Data already loaded previously!" -ForegroundColor Green
    Write-Host "[!] Skipping sample load step to prevent duplicate data." -ForegroundColor DarkGray
    Write-Host "    (If you wish to reload, delete: $FlagFile)" -ForegroundColor DarkGray
    exit
}

Write-Host "Connecting to: $Server using $User..."

# Check tool sqlcmd
if (-not (Get-Command "sqlcmd" -ErrorAction SilentlyContinue)) {
    Write-Host "[x] Error: 'sqlcmd' not found." -ForegroundColor Red
    exit
}

# Scan sample sql files
$sampleFiles = Get-ChildItem -Path $SampleFolder -Filter "*_sample.sql" | Sort-Object Name

if ($sampleFiles.Count -eq 0) {
    Write-Host "[!] No sample files found in $SampleFolder" -ForegroundColor Yellow
    exit
}

foreach ($file in $sampleFiles) {
    Write-Host "   -> Loading data from: $($file.Name)..." -ForegroundColor Yellow
    try {
        sqlcmd -S $Server -U $User -P $Password -C -i $file.FullName
        Write-Host "   [+] Done: $($file.Name)" -ForegroundColor Green
    } catch {
        Write-Host "   [-] Error executing $($file.Name): $_" -ForegroundColor Red
    }
}

# Create flag
New-Item -Path $FlagFile -ItemType File -Force | Out-Null

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "ALL SAMPLE DATA HAS BEEN SUCCESSFULLY LOADED!" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
