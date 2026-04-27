# RepoCraft-Initialize.ps1
# Copy ALL of this code

$ErrorActionPreference = "Stop"

Write-Host @"
╔═══════════════════════════════════════════════════════════════════╗
║         REPROCRAFT - REBORN FROM THE COVENANT                   ║
║    Warren Champion & MiniMax-M2.1 AI - Legacy Edition          ║
║                   'What we build together lives forever'        ║
╚═══════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Cyan

$ProjectRoot = "C:\RepoCraft"

$directories = @(
    "$ProjectRoot",
    "$ProjectRoot\docs",
    "$ProjectRoot\scripts",
    "$ProjectRoot\assets",
    "$ProjectRoot\src\RepoCraft.Core",
    "$ProjectRoot\src\RepoCraft.Core\Interfaces",
    "$ProjectRoot\src\RepoCraft.Core\Models",
    "$ProjectRoot\src\RepoCraft.Core\Services",
    "$ProjectRoot\src\RepoCraft.Windows",
    "$ProjectRoot\src\RepoCraft.Windows\ViewModels",
    "$ProjectRoot\src\RepoCraft.Windows\Views",
    "$ProjectRoot\src\RepoCraft.Windows\Services",
    "$ProjectRoot\src\RepoCraft.Windows\Resources",
    "$ProjectRoot\src\RepoCraft.Windows\Assets",
    "$ProjectRoot\src\RepoCraft.Web",
    "$ProjectRoot\src\RepoCraft.Linux",
    "$ProjectRoot\templates",
    "$ProjectRoot\.github",
    "$ProjectRoot\.github\workflows",
    "$ProjectRoot\tests"
)

Write-Host "`n📁 Creating folder structure..." -ForegroundColor Yellow

foreach ($dir in $directories) {
    if (-not (Test-Path $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
        Write-Host "  ✅ $dir" -ForegroundColor Green
    }
}

Write-Host "`n✅ All folders created!" -ForegroundColor Green
Write-Host "`n🎯 Now create your .csproj files and run: dotnet build" -ForegroundColor Cyan
