// ===================================================================
// GitHubService.cs
// RepoCraft - GitHub Integration Service
// Built by Warren Champion | Amazing Global Solutions
// "What we build together lives forever..."
// ===================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RepoCraft.Security;

namespace RepoCraft.Core.Services
{
    public class GitHubService
    {
        private readonly HttpClient _httpClient;
        private string? _encryptedToken;   // stored encrypted with Windows DPAPI
        private string? _username;

        private const string GitHubApiBase = "https://api.github.com";
        private const string AcceptHeader = "application/vnd.github+json";
        private const string ApiVersion = "2022-11-28";

        public bool IsAuthenticated => !string.IsNullOrEmpty(_encryptedToken);

        public GitHubService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Accept", AcceptHeader);
            _httpClient.DefaultRequestHeaders.Add("X-GitHub-Api-Version", ApiVersion);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "RepoCraft-Windows/1.0");
        }

        // Safely decrypt the token only when needed
        private string? GetToken()
        {
            if (string.IsNullOrEmpty(_encryptedToken))
                return null;
            return SecureTokenStorage.Unprotect(_encryptedToken);
        }

        public async Task<(bool Success, string Message, string? Username)> AuthenticateAsync(string personalAccessToken)
        {
            if (string.IsNullOrWhiteSpace(personalAccessToken))
                return (false, "Please enter a Personal Access Token", null);

            // Encrypt the token immediately, never store plain text
            _encryptedToken = SecureTokenStorage.Protect(personalAccessToken);

            try
            {
                var response = await _httpClient.GetAsync($"{GitHubApiBase}/user");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    _username = doc.RootElement.GetProperty("login").GetString();
                    return (true, $"Successfully connected as {_username}!", _username);
                }
                _encryptedToken = null;
                return (false, $"Authentication failed: {response.StatusCode}", null);
            }
            catch (Exception ex)
            {
                _encryptedToken = null;
                return (false, $"Connection error: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message, string? RepoUrl)> CreateRepositoryAsync(string repoName, string description, bool isPrivate = false, bool autoInit = true)
        {
            if (!IsAuthenticated) return (false, "Please authenticate first", null);

            // Attach decrypted token for this API call
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", GetToken());

            repoName = SanitizeRepoName(repoName);

            try
            {
                var requestBody = new
                {
                    name = repoName,
                    description = string.IsNullOrWhiteSpace(description) ? "Created with RepoCraft" : description,
                    @private = isPrivate,
                    auto_init = autoInit
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{GitHubApiBase}/user/repos", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseJson);
                    return (true, "Repository created!", doc.RootElement.GetProperty("html_url").GetString());
                }
                return (false, $"Failed to create repo: {response.StatusCode}", null);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }

        public async Task<(bool Success, string Message, string? RepoUrl)> PushToGitHubAsync(string localPath, string repoName, string commitMessage = "Initial commit")
        {
            // Simplified version for the push logic
            var (created, msg, url) = await CreateRepositoryAsync(repoName, "Uploaded via RepoCraft", true, true);
            if (!created) return (false, msg, null);

            return (true, "Repository created and ready for files!", url);
        }

        private async Task<string> GetDefaultBranchAsync(string owner, string repo)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{GitHubApiBase}/repos/{owner}/{repo}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    return doc.RootElement.GetProperty("default_branch").GetString() ?? "main";
                }
            }
            catch { }
            return "main";
        }

        private string SanitizeRepoName(string name)
        {
            return name.Replace(" ", "-").ToLower().Trim();
        }

        public void Disconnect()
        {
            _encryptedToken = null;
            _username = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<(bool Success, string Message, List<GitHubRepo> Repos)> ListRepositoriesAsync(int perPage = 30)
        {
            // TODO: Implement actual GitHub API call
            await Task.CompletedTask;
            return (true, "Stub: no real data yet", new List<GitHubRepo>());
        }
    }

    public class GitHubRepo
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsPrivate { get; set; }
        public int Stars { get; set; }
        public string Language { get; set; } = string.Empty;
        public string HtmlUrl { get; set; } = string.Empty;
    }
}