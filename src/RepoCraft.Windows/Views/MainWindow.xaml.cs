using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using RepoCraft.Core.Services;
using System.Text.Json;
using System.IO;

namespace RepoCraft.Windows.Views;

public partial class MainWindow : Window
{
    private string _selectedTemplate = "React";
    private DnaAnalyzerService _dnaService = new();
    private GitHubService _gitHubService = new();
    
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        PanelHome.Visibility = Visibility.Collapsed;
        PanelQuickStart.Visibility = Visibility.Collapsed;
        PanelTemplates.Visibility = Visibility.Collapsed;
        PanelProjects.Visibility = Visibility.Collapsed;
        PanelSecurity.Visibility = Visibility.Collapsed;
        PanelSupport.Visibility = Visibility.Collapsed;
        PanelDna.Visibility = Visibility.Collapsed;
        PanelGitHub.Visibility = Visibility.Collapsed;  // NEW
        
        ResetButtonColors();
        
        if (sender is Button btn)
        {
            btn.Background = new SolidColorBrush(Color.FromRgb(236, 72, 153));
            
            switch (btn.Tag?.ToString())
            {
                case "Home": PanelHome.Visibility = Visibility.Visible; break;
                case "QuickStart": PanelQuickStart.Visibility = Visibility.Visible; break;
                case "Templates": PanelTemplates.Visibility = Visibility.Visible; break;
                case "Projects": PanelProjects.Visibility = Visibility.Visible; break;
                case "Security": PanelSecurity.Visibility = Visibility.Visible; break;
                case "Support": PanelSupport.Visibility = Visibility.Visible; break;
                case "Dna": PanelDna.Visibility = Visibility.Visible; break;
                case "GitHub": PanelGitHub.Visibility = Visibility.Visible; break;  // NEW
            }
        }
    }
    
    private void ResetButtonColors()
    {
        var defaultBg = new SolidColorBrush(Color.FromRgb(49, 46, 129));
        BtnHome.Background = defaultBg;
        BtnQuickStart.Background = defaultBg;
        BtnTemplates.Background = defaultBg;
        BtnProjects.Background = defaultBg;
        BtnSecurity.Background = defaultBg;
        BtnSupport.Background = defaultBg;
        BtnDna.Background = defaultBg;
        BtnGitHub.Background = defaultBg;  // NEW
    }
    
    private void GetStarted_Click(object sender, RoutedEventArgs e)
    {
        NavButton_Click(BtnQuickStart, e);
    }
    
    private void TemplateSelect_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            BtnTemplateReact.Background = new SolidColorBrush(Colors.White);
            BtnTemplatePython.Background = new SolidColorBrush(Colors.White);
            BtnTemplateNodeJS.Background = new SolidColorBrush(Colors.White);
            BtnTemplateCustom.Background = new SolidColorBrush(Colors.White);
            
            _selectedTemplate = btn.Tag?.ToString() ?? "React";
            btn.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));
        }
    }
    
    private void CreateProject_Click(object sender, RoutedEventArgs e)
    {
        var projectName = TxtProjectName.Text;
        
        if (string.IsNullOrWhiteSpace(projectName))
        {
            MessageBox.Show("Please enter a project name!", "Error");
            return;
        }
        
        try
        {
            var templateService = new TemplateService();
            var outputFolder = @"C:\Users\champ\Documents\RepoCraftProjects";
            
            if (!System.IO.Directory.Exists(outputFolder))
            {
                System.IO.Directory.CreateDirectory(outputFolder);
            }
            
            var result = templateService.CreateProject(_selectedTemplate, projectName, outputFolder);
            MessageBox.Show(result, "Project Created");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message, "Error");
        }
    }
    
    private void BrowseDna_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Select Project Folder to Analyze" };
        if (dialog.ShowDialog() == true)
        {
            TxtDnaPath.Text = dialog.FolderName;
        }
    }
    
    private async void AnalyzeDna_Click(object sender, RoutedEventArgs e)
    {
        var path = TxtDnaPath.Text;
        
        if (string.IsNullOrWhiteSpace(path))
        {
            MessageBox.Show("Please select a project folder!", "Error");
            return;
        }
        
        try
        {
            // Show loading spinner
            DnaLoadingCard.Visibility = Visibility.Visible;
            DnaResultsCard.Visibility = Visibility.Collapsed;
            
            // Small delay to show spinner
            await Task.Delay(100);
            
            var dna = await _dnaService.AnalyzeProjectAsync(path);
            
            // Hide spinner
            DnaLoadingCard.Visibility = Visibility.Collapsed;
            
            if (!string.IsNullOrEmpty(dna.Error))
            {
                MessageBox.Show(dna.Error, "Error");
                return;
            }
            
            // Show results
            TxtDnaProjectName.Text = dna.ProjectName;
            TxtDnaFileCount.Text = dna.TotalFiles.ToString();
            TxtDnaDependencies.Text = dna.Dependencies.Count > 0 
                ? string.Join(", ", dna.Dependencies.Take(10)) + (dna.Dependencies.Count > 10 ? "..." : "")
                : "None detected";
            
            DnaTechPanel.Children.Clear();
            foreach (var tech in dna.Technologies)
            {
                var border = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(37, 99, 235)),
                    CornerRadius = new CornerRadius(15),
                    Padding = new Thickness(10, 5, 10, 5),
                    Margin = new Thickness(0, 0, 5, 5)
                };
                border.Child = new TextBlock { Text = tech, Foreground = Brushes.White, FontSize = 12 };
                DnaTechPanel.Children.Add(border);
            }
            
            DnaInsights.ItemsSource = dna.Insights;
            DnaResultsCard.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            DnaLoadingCard.Visibility = Visibility.Collapsed;
            MessageBox.Show("Error: " + ex.Message, "Error");
        }
    }
    
    // ============================================================
    // GITHUB INTEGRATION METHODS
    // Built by Warren Champion | Amazing Global Solutions
    // ============================================================
    
    private async void GitHubConnect_Click(object sender, RoutedEventArgs e)
    {
        var pat = TxtGitHubPat.Password;
        
        if (string.IsNullOrWhiteSpace(pat))
        {
            ShowGitHubStatus("⚠️ Please enter your Personal Access Token", true);
            return;
        }
        
        ShowGitHubLoading("Connecting to GitHub...");
        
        var (success, message, username) = await _gitHubService.AuthenticateAsync(pat);
        
        HideGitHubLoading();
        
        if (success)
        {
            GitHubLoginPanel.Visibility = Visibility.Collapsed;
            GitHubConnectedPanel.Visibility = Visibility.Visible;
            TxtGitHubUsername.Text = username;
            BtnGitHubPush.IsEnabled = true;
            BtnGitHubRefresh.IsEnabled = true;
            ShowGitHubStatus("✅ " + message);
            
            // Load repositories
            GitHubRefreshRepos_Click(sender, e);
        }
        else
        {
            ShowGitHubStatus("❌ " + message, true);
        }
    }
    
    private void GitHubDisconnect_Click(object sender, RoutedEventArgs e)
    {
        _gitHubService.Disconnect();
        GitHubLoginPanel.Visibility = Visibility.Visible;
        GitHubConnectedPanel.Visibility = Visibility.Collapsed;
        TxtGitHubPat.Password = "";
        TxtGitHubUsername.Text = "";
        BtnGitHubPush.IsEnabled = false;
        BtnGitHubRefresh.IsEnabled = false;
        GitHubRepoList.ItemsSource = null;
        TxtGitHubNoRepos.Visibility = Visibility.Visible;
        ShowGitHubStatus("🔒 Disconnected from GitHub");
    }
    
    private void BrowseGitHubFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Select Project Folder to Push to GitHub" };
        if (dialog.ShowDialog() == true)
        {
            TxtGitHubLocalPath.Text = dialog.FolderName;
            
            // Auto-fill repo name from folder name
            if (string.IsNullOrEmpty(TxtGitHubRepoName.Text))
            {
                var folderName = System.IO.Path.GetFileName(dialog.FolderName);
                TxtGitHubRepoName.Text = folderName.Replace(" ", "-").ToLower();
            }
        }
    }
    
    private async void GitHubPush_Click(object sender, RoutedEventArgs e)
    {
        var localPath = TxtGitHubLocalPath.Text;
        var repoName = TxtGitHubRepoName.Text;
        var isPrivate = ChkGitHubPrivate.IsChecked ?? false;
        
        if (string.IsNullOrWhiteSpace(localPath) || string.IsNullOrWhiteSpace(repoName))
        {
            ShowGitHubStatus("⚠️ Please fill in all fields", true);
            return;
        }
        
        if (!System.IO.Directory.Exists(localPath))
        {
            ShowGitHubStatus("❌ Folder does not exist: " + localPath, true);
            return;
        }
        
        BtnGitHubPush.IsEnabled = false;
        ShowGitHubLoading("🚀 Pushing to GitHub...");
        
        var (success, message, repoUrl) = await _gitHubService.PushToGitHubAsync(
            localPath,
            repoName,
            $"Initial commit - Created with RepoCraft by Warren Champion | Amazing Global Solutions\n\n\"What we build together lives forever...\""
        );
        
        HideGitHubLoading();
        BtnGitHubPush.IsEnabled = true;
        
        if (success)
        {
            ShowGitHubStatus("✅ " + message);
            
            // Ask to open in browser
            if (!string.IsNullOrEmpty(repoUrl))
            {
                var result = MessageBox.Show(
                    $"Successfully pushed!\n\n{repoUrl}\n\nOpen in browser?",
                    "Success!",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);
                
                if (result == MessageBoxResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = repoUrl,
                        UseShellExecute = true
                    });
                }
            }
            
            // Refresh repo list
            GitHubRefreshRepos_Click(sender, e);
        }
        else
        {
            ShowGitHubStatus("❌ " + message, true);
        }
    }
    
    private async void GitHubRefreshRepos_Click(object sender, RoutedEventArgs e)
    {
        if (!_gitHubService.IsAuthenticated)
        {
            TxtGitHubNoRepos.Text = "Please connect to GitHub first";
            TxtGitHubNoRepos.Visibility = Visibility.Visible;
            return;
        }
        
        BtnGitHubRefresh.IsEnabled = false;
        ShowGitHubLoading("📋 Loading repositories...");
        
        var (success, message, repos) = await _gitHubService.ListRepositoriesAsync(50);
        
        HideGitHubLoading();
        BtnGitHubRefresh.IsEnabled = true;
        
        if (success && repos != null)
        {
            GitHubRepoList.ItemsSource = repos;
            TxtGitHubNoRepos.Visibility = repos.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            
            if (repos.Count == 0)
                TxtGitHubNoRepos.Text = "No repositories found. Push your first project!";
        }
        else
        {
            ShowGitHubStatus("❌ " + message, true);
        }
    }
    
    private void OpenGitHubRepo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string url)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
    }
    
    private void ShowGitHubLoading(string message)
    {
        GitHubLoadingCard.Visibility = Visibility.Visible;
        TxtGitHubProgress.Text = message;
    }
    
    private void HideGitHubLoading()
    {
        GitHubLoadingCard.Visibility = Visibility.Collapsed;
    }
    
    private void ShowGitHubStatus(string message, bool isError = false)
    {
        GitHubStatusCard.Visibility = Visibility.Visible;
        TxtGitHubStatus.Text = message;
        GitHubStatusCard.Background = isError 
            ? new SolidColorBrush(Color.FromRgb(239, 68, 68))  // Red
            : new SolidColorBrush(Color.FromRgb(5, 150, 105)); // Green
    }
        // ===================================================================
        // 💎 LOGO & SPONSORSHIP FEATURES
        // Built by Warren Champion | Amazing Global Solutions
        // "What we build together lives forever..."
        // ===================================================================

        private string _logoPath = "";
        private string _appSettingsPath = "";

        private void LoadSettings()
        {
            try
            {
                _appSettingsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "RepoCraft",
                    "settings.json"
                );

                if (File.Exists(_appSettingsPath))
                {
                    var json = File.ReadAllText(_appSettingsPath);
                    var settings = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                    if (settings != null)
                    {
                        if (settings.TryGetValue("LogoPath", out var logoPath))
                        {
                            _logoPath = logoPath;
                            TxtLogoPath.Text = logoPath;
                            LoadLogoPreview(logoPath);
                        }
                        if (settings.TryGetValue("DefaultPath", out var defaultPath))
                            TxtDefaultPath.Text = defaultPath;
                        if (settings.TryGetValue("Developer", out var developer))
                            TxtDeveloper.Text = developer;
                        if (settings.TryGetValue("Company", out var company))
                            TxtCompany.Text = company;
                        if (settings.TryGetValue("ShowLogo", out var showLogo))
                            ChkShowLogo.IsChecked = showLogo == "true";
                    }
                }
            }
            catch { /* Settings load failure is non-critical */ }
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_appSettingsPath)!);
                var settings = new Dictionary<string, string>
                {
                    { "LogoPath", _logoPath },
                    { "DefaultPath", TxtDefaultPath.Text },
                    { "Developer", TxtDeveloper.Text },
                    { "Company", TxtCompany.Text },
                    { "ShowLogo", ChkShowLogo.IsChecked == true ? "true" : "false" }
                };
                var json = System.Text.Json.JsonSerializer.Serialize(settings);
                File.WriteAllText(_appSettingsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save settings: " + ex.Message, "Error");
            }
        }

        private void BrowseLogo_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select Logo Image",
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All Files|*.*",
                CheckFileExists = true
            };
            if (dialog.ShowDialog() == true)
            {
                _logoPath = dialog.FileName;
                TxtLogoPath.Text = _logoPath;
                LoadLogoPreview(_logoPath);
                SaveSettings();
            }
        }

        private void LoadLogoPreview(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(path);
                    bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    LogoImage.Source = bitmap;
                    LogoPreview.Visibility = Visibility.Visible;
                }
                else
                {
                    LogoPreview.Visibility = Visibility.Collapsed;
                }
            }
            catch
            {
                LogoPreview.Visibility = Visibility.Collapsed;
            }
        }

        private void ChkShowLogo_Click(object sender, RoutedEventArgs e)
        {
            SaveSettings();
        }

        private void BrowseDefaultPath_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog { Title = "Select Default Projects Folder" };
            if (dialog.ShowDialog() == true)
            {
                TxtDefaultPath.Text = dialog.FolderName;
                SaveSettings();
            }
        }

        private void OpenKoFi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://ko-fi.com/champsurfer",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Ko-Fi: " + ex.Message, "Error");
            }
        }

        private void OpenPayPal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://www.paypal.com/paypalme/champsurfer",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open PayPal: " + ex.Message, "Error");
            }
        }

        private void OpenRepoCraftRepo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://github.com/TBD-AmazingGlobalSolutions/RepoCraft",
                    UseShellExecute = true
                });
            }
            catch
            {
                MessageBox.Show("Could not open GitHub. Please visit https://github.com/TBD-AmazingGlobalSolutions/RepoCraft", "Info");
            }   // closes catch
        }       // closes OpenRepoCraftRepo_Click
  
        private void OpenDocs_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://github.com/TBD-AmazingGlobalSolutions/RepoCraft#readme",
                    UseShellExecute = true
                });
            }
            catch { /* Non-critical */ }
        }
}
