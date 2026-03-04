param (
    [string]$Server = "localhost",
    [string]$User = "sa",
    [string]$Password = "12345"
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$DbFolder = Join-Path $ScriptDir "Database"

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "STARTING DATABASE INITIALIZATION" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Connecting to: $Server using $User..."

# Check tool sqlcmd
if (-not (Get-Command "sqlcmd" -ErrorAction SilentlyContinue)) {
    Write-Host "[x] Error: 'sqlcmd' not found. Please install SQL Server Command Line Utilities." -ForegroundColor Red
    exit
}

# Scan all sql files in Database folder
$sqlFiles = Get-ChildItem -Path $DbFolder -Filter "*.sql" | Sort-Object Name

if ($sqlFiles.Count -eq 0) {
    Write-Host "[!] No script files found in $DbFolder" -ForegroundColor Yellow
    exit
}

foreach ($file in $sqlFiles) {
    Write-Host "   -> Executing: $($file.Name)..." -ForegroundColor Yellow
    try {
        # Run sqlcmd
        sqlcmd -S $Server -U $User -P $Password -C -i $file.FullName
        Write-Host "   [+] Done: $($file.Name)" -ForegroundColor Green
    } catch {
        Write-Host "   [-] Error executing $($file.Name): $_" -ForegroundColor Red
    }
}

Write-Host "===========================================" -ForegroundColor Cyan
Write-Host "DATABASE INITIALIZATION COMPLETED!" -ForegroundColor Cyan
Write-Host "===========================================" -ForegroundColor Cyan
