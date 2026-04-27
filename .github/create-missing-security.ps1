# Creates the two missing security files.

$GitHubDir = "C:\RepoCraft\.github"

# dependabot.yml
@'
version: 2
updates:
  - package-ecosystem: "nuget"
    directory: "/"
    schedule:
      interval: "weekly"
    open-pull-requests-limit: 5
    labels:
      - "dependencies"
      - ".NET"

  - package-ecosystem: "npm"
    directory: "/"
    schedule:
      interval: "weekly"
    open-pull-requests-limit: 5
    labels:
      - "dependencies"
      - "javascript"

  - package-ecosystem: "github-actions"
    directory: "/"
    schedule:
      interval: "weekly"
    open-pull-requests-limit: 5
    labels:
      - "dependencies"
      - "ci/cd"
'@ | Out-File -FilePath (Join-Path $GitHubDir "dependabot.yml") -Encoding UTF8

# CODEOWNERS
@'
# Global owner for all files
* @WarrenChampion
'@ | Out-File -FilePath (Join-Path $GitHubDir "CODEOWNERS") -Encoding UTF8

Write-Host "✅ Missing security files created!" -ForegroundColor Green