# setup-security.ps1
# Creates all RepoCraft security foundation files automatically.

$RepoRoot = "C:\RepoCraft"

# Ensure .github directory exists
$GitHubDir = Join-Path $RepoRoot ".github"
New-Item -ItemType Directory -Path $GitHubDir -Force | Out-Null

# 1. .gitignore
@'
# ==============
# RepoCraft .gitignore
# Prevents committing secrets, builds, and OS junk
# ==============

# Secrets & credentials
.env
*.env
*.env.*
*.secret
*.token
*.key
*.pem
*.pfx
secrets.json
appsettings.Development.json

# .NET
bin/
obj/
*.suo
*.user
*.userosscache
*.sln.docstates
*.userprefs
packages/
*.nupkg

# Node / React / Next.js
node_modules/
.next/
out/
.yarn/
npm-debug.log*
yarn-debug.log*
yarn-error.log*

# Python
__pycache__/
*.py[cod]
*.pyo
*.egg-info/
dist/
build/
.venv/
venv/

# IDE & OS
.vs/
.vscode/
.idea/
*.swp
*.swo
*~
.DS_Store
Thumbs.db
'@ | Out-File -FilePath (Join-Path $RepoRoot ".gitignore") -Encoding UTF8

# 2. SECURITY_CHECKLIST.md
@'
# 🔒 RepoCraft Security Checklist

## Before Every Commit
- [ ] No .env files in commit
- [ ] No API keys or tokens in code
- [ ] No hardcoded passwords
- [ ] No real email addresses (use placeholders)
- [ ] No personal information

## Template Security Rules

### Python (Django, Flask)
```python
# ✅ CORRECT - Use environment variable
SECRET_KEY = os.environ.get('SECRET_KEY')

# ❌ WRONG - Never hardcode!
SECRET_KEY = 'my-secret-key'