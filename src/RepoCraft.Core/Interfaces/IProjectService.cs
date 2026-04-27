namespace RepoCraft.Core.Interfaces;

public interface IProjectService
{
    Task<ProjectResult> CreateProjectAsync(ProjectConfig config);
    Task<List<ProjectInfo>> GetRecentProjectsAsync();
    Task<bool> ValidateProjectNameAsync(string name);
    Task<List<string>> GetAvailableTemplatesAsync();
}

public class ProjectConfig
{
    public string Name { get; set; } = string.Empty;
    public string Template { get; set; } = "custom";
    public string Description { get; set; } = string.Empty;
    public bool IsPrivate { get; set; } = false;
    public string Owner { get; set; } = string.Empty;
}

public class ProjectResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public string? ProjectPath { get; set; }
    public string? RepositoryUrl { get; set; }
    public ProjectInfo? Project { get; set; }
}

public class ProjectInfo
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Template { get; set; } = string.Empty;
    public string Visibility { get; set; } = "Public";
    public DateTime CreatedAt { get; set; }
    public DateTime LastActivity { get; set; }
    public string Status { get; set; } = "Active";
}
