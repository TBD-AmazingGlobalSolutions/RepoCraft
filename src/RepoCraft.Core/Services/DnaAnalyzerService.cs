using System.Text.Json;

namespace RepoCraft.Core.Services;

public class DnaAnalyzerService
{
    public async Task<ProjectDna> AnalyzeProjectAsync(string projectPath)
    {
        var dna = new ProjectDna
        {
            ProjectName = Path.GetFileName(projectPath),
            AnalyzedAt = DateTime.Now,
            Path = projectPath
        };

        if (!Directory.Exists(projectPath))
        {
            dna.Error = "Project folder does not exist!";
            return dna;
        }

        var files = Directory.GetFiles(projectPath, "*", SearchOption.AllDirectories)
            .Where(f => !f.Contains("\\node_modules\\") && 
                       !f.Contains("\\bin\\") && 
                       !f.Contains("\\obj\\") &&
                       !f.Contains("\\.git\\"))
            .ToList();

        dna.TotalFiles = files.Count;

        foreach (var file in files)
        {
            var ext = Path.GetExtension(file).ToLower();
            var relativePath = file.Replace(projectPath, "").TrimStart('\\');

            dna.Files.Add(new ProjectFileInfo
            {
                Name = Path.GetFileName(file),
                Path = relativePath,
                Extension = ext,
                Size = new FileInfo(file).Length
            });

            AnalyzeFileContent(file, dna);
        }

        DetermineTechnologies(dna);
        GenerateInsights(dna);

        return dna;
    }

    private void AnalyzeFileContent(string file, ProjectDna dna)
    {
        var content = "";
        try
        {
            content = File.ReadAllText(file).ToLower();
        }
        catch { return; }

        var filename = Path.GetFileName(file).ToLower();

        if (filename == "package.json")
        {
            dna.Technologies.Add("Node.js");
            try
            {
                var json = JsonDocument.Parse(File.ReadAllText(file));
                if (json.RootElement.TryGetProperty("dependencies", out var deps))
                {
                    foreach (var dep in deps.EnumerateObject())
                        dna.Dependencies.Add(dep.Name);
                }
            }
            catch { }
        }

        if (filename == "requirements.txt" || filename == "pyproject.toml")
        {
            dna.Technologies.Add("Python");
            foreach (var line in File.ReadAllLines(file))
            {
                if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("#"))
                    dna.Dependencies.Add(line.Split("=")[0].Split(">")[0].Trim());
            }
        }

        if (content.Contains("react") || (filename == "package.json" && content.Contains("react-scripts")))
        {
            dna.Technologies.Add("React");
        }

        if (content.Contains("vue") || filename == "vue.config.js")
        {
            dna.Technologies.Add("Vue.js");
        }

        if (filename == "angular.json" || content.Contains("@angular/core"))
        {
            dna.Technologies.Add("Angular");
        }

        if (content.Contains("flask"))
        {
            dna.Technologies.Add("Flask");
        }

        if (filename == "manage.py" || content.Contains("django"))
        {
            dna.Technologies.Add("Django");
        }

        if (filename.EndsWith(".csproj") || filename.EndsWith(".sln"))
        {
            dna.Technologies.Add(".NET/C#");
        }

        if (file.EndsWith(".html") || file.EndsWith(".htm"))
        {
            dna.HasWebFiles = true;
        }

        if (file.EndsWith(".css") || file.EndsWith(".scss") || file.EndsWith(".sass"))
        {
            dna.HasStyling = true;
        }

        if (file.EndsWith(".ts") || file.EndsWith(".tsx"))
        {
            dna.Technologies.Add("TypeScript");
        }
    }

    private void DetermineTechnologies(ProjectDna dna)
    {
        dna.Technologies = dna.Technologies.Distinct().ToList();
        
        if (dna.Technologies.Count == 0)
            dna.Technologies.Add("Unknown");
    }

    private void GenerateInsights(ProjectDna dna)
    {
        var insights = new List<string>();

        if (dna.Technologies.Contains("Node.js"))
            insights.Add("✅ Node.js project detected - Great for APIs and web servers!");

        if (dna.Technologies.Contains("React"))
            insights.Add("✅ React frontend - Modern and popular!");

        if (dna.Technologies.Contains("Python"))
            insights.Add("✅ Python project - Versatile and powerful!");

        if (dna.Dependencies.Count > 10)
            insights.Add($"📦 {dna.Dependencies.Count} dependencies - Well-established project!");

        if (dna.TotalFiles > 50)
            insights.Add($"📁 {dna.TotalFiles} files - Comprehensive codebase!");

        if (dna.HasWebFiles && dna.HasStyling)
            insights.Add("🌐 Web application with styling - Full-stack ready!");

        if (dna.Technologies.Contains(".NET/C#"))
            insights.Add("💻 .NET application - Enterprise-grade!");

        if (insights.Count == 0)
            insights.Add("💡 Consider adding a package manager to track dependencies!");

        dna.Insights = insights;
    }
}

public class ProjectDna
{
    public string ProjectName { get; set; } = "";
    public DateTime AnalyzedAt { get; set; }
    public string Path { get; set; } = "";
    public int TotalFiles { get; set; }
    public List<string> Technologies { get; set; } = new();
    public List<string> Dependencies { get; set; } = new();
    public List<ProjectFileInfo> Files { get; set; } = new();
    public List<string> Insights { get; set; } = new();
    public bool HasWebFiles { get; set; }
    public bool HasStyling { get; set; }
    public string? Error { get; set; }
}

public class ProjectFileInfo
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string Extension { get; set; } = "";
    public long Size { get; set; }
}
