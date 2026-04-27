# Create-TemplateFolders.ps1
# Run this to create all template folders automatically

$templatesRoot = "C:\RepoCraft\templates"

# React folders
$reactFolders = @(
    "$templatesRoot\React",
    "$templatesRoot\React\src",
    "$templatesRoot\React\public"
)

# Python folders
$pythonFolders = @(
    "$templatesRoot\Python"
)

# NodeJS folders
$nodejsFolders = @(
    "$templatesRoot\NodeJS",
    "$templatesRoot\NodeJS\routes"
)

# Custom folders
$customFolders = @(
    "$templatesRoot\Custom"
)

# Create all folders
$allFolders = $reactFolders + $pythonFolders + $nodejsFolders + $customFolders

Write-Host "Creating template folders..." -ForegroundColor Cyan

foreach ($folder in $allFolders) {
    if (-not (Test-Path $folder)) {
        New-Item -ItemType Directory -Path $folder -Force | Out-Null
        Write-Host "  ✅ Created: $folder" -ForegroundColor Green
    }
}

Write-Host "`nAll template folders created!" -ForegroundColor Yellow
Write-Host "`nNow create these files:" -ForegroundColor White
# Create-TemplateFolders.ps1
# Run this to create all template folders automatically

$templatesRoot = "C:\RepoCraft\templates"

# React folders
$reactFolders = @(
    "$templatesRoot\React",
    "$templatesRoot\React\src",
    "$templatesRoot\React\public"
)

# Python folders
$pythonFolders = @(
    "$templatesRoot\Python"
)

# NodeJS folders
$nodejsFolders = @(
    "$templatesRoot\NodeJS",
    "$templatesRoot\NodeJS\routes"
)

# Custom folders
$customFolders = @(
    "$templatesRoot\Custom"
)

# Create all folders
$allFolders = $reactFolders + $pythonFolders + $nodejsFolders + $customFolders

Write-Host "Creating template folders..." -ForegroundColor Cyan

foreach ($folder in $allFolders) {
    if (-not (Test-Path $folder)) {
        New-Item -ItemType Directory -Path $folder -Force | Out-Null
        Write-Host "  ✅ Created: $folder" -ForegroundColor Green
    }
}

Write-Host "`nAll template folders created!" -ForegroundColor Yellow
Write-Host "`nNow create these files:" -ForegroundColor White
