namespace RepoCraft.Core.Services;

public class TemplateService
{
    private readonly string _templatesPath = string.Empty;

    public TemplateService()
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        
        var pathsToTry = new[]
        {
            Path.Combine(baseDir, "..", "..", "..", "..", "templates"),
            Path.Combine(baseDir, "..", "..", "..", "templates"),
            Path.Combine(baseDir, "templates"),
            Path.Combine(Directory.GetCurrentDirectory(), "templates"),
            "C:\\RepoCraft\\templates"
        };

        foreach (var path in pathsToTry)
        {
            var fullPath = Path.GetFullPath(path);
            if (Directory.Exists(fullPath))
            {
                _templatesPath = fullPath;
                break;
            }
        }
    }

    public List<string> GetAvailableTemplates()
    {
        var templates = new List<string>();
        
        if (Directory.Exists(_templatesPath))
        {
            templates.AddRange(Directory.GetDirectories(_templatesPath)
                .Select(Path.GetFileName)
                .Where(n => n != null)
                .Cast<string>());
        }
        
        return templates;
    }

    public string CreateProject(string templateName, string projectName, string outputFolder)
    {
        if (string.IsNullOrEmpty(_templatesPath))
        {
            return "Templates directory was not found. Please ensure the repository templates folder exists.";
        }

        var templatePath = Path.Combine(_templatesPath, templateName);
        
        if (!Directory.Exists(templatePath))
        {
            return $"Template '{templateName}' not found!";
        }

        // Create project folder
        var projectPath = Path.Combine(outputFolder, projectName);
        
        if (Directory.Exists(projectPath))
        {
            return $"Project '{projectName}' already exists!";
        }

        Directory.CreateDirectory(projectPath);

        // Copy all files
        CopyDirectory(templatePath, projectPath);

        // Replace placeholders
        ReplaceInFiles(projectPath, "{{PROJECT_NAME}}", projectName);
        ReplaceInFiles(projectPath, "{{DESCRIPTION}}", $"Created with {templateName} template");

        return $"✅ Project '{projectName}' created successfully at {projectPath}!";
    }

    private void CopyDirectory(string source, string destination)
    {
        foreach (var file in Directory.GetFiles(source))
        {
            var destFile = Path.Combine(destination, Path.GetFileName(file));
            File.Copy(file, destFile, true);
        }

        foreach (var dir in Directory.GetDirectories(source))
        {
            var destDir = Path.Combine(destination, Path.GetFileName(dir));
            Directory.CreateDirectory(destDir);
            CopyDirectory(dir, destDir);
        }
    }

    private void ReplaceInFiles(string path, string search, string replace)
    {
        foreach (var file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
        {
            try
            {
                var content = File.ReadAllText(file);
                if (content.Contains(search))
                {
                    content = content.Replace(search, replace);
                    File.WriteAllText(file, content);
                }
            }
            catch { }
        }
    }
}
