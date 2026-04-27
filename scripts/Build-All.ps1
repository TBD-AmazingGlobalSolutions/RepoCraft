# Build-All.ps1
param(
    [switch]$Release
)

$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path $PSScriptRoot -Parent
$Config = if ($Release) { "Release" } else { "Debug" }

Write-Host "🏗️ Building RepoCraft..." -ForegroundColor Cyan

# Restore and build
dotnet restore "$ProjectRoot\RepoCraft.sln"
dotnet build "$ProjectRoot\RepoCraft.sln" --configuration $Config

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Build successful!" -ForegroundColor Green
    
    # List executables
    Write-Host "`n📦 Executables:" -ForegroundColor Yellow
    Get-ChildItem "$ProjectRoot\src\RepoCraft.Windows\bin\$Config\net8.0-windows\*.exe" -ErrorAction SilentlyContinue | ForEach-Object {
        Write-Host "  $($_.Name) - $($_.FullName)" -ForegroundColor White
    }
} else {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    exit 1
}
