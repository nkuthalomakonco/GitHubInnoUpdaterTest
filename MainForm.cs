using System.Diagnostics;
using System.Reflection;
using System.Text.Json;

namespace GitHubInnoUpdaterTest;

public sealed class MainForm : Form
{
    // CHANGE THESE:
    private const string GitHubOwner = "nkuthalomakonco";
    private const string GitHubRepo = "GitHubInnoUpdaterTest";
    private const string InstallerAssetName = "GitHubInnoUpdaterTest-Setup.exe";

    private readonly Label versionLabel = new();
    private readonly Button updateButton = new();
    private readonly TextBox logBox = new();

    public MainForm()
    {
        Text = "GitHub + Inno Setup Updater Test";
        Width = 620;
        Height = 430;
        StartPosition = FormStartPosition.CenterScreen;

        var title = new Label
        {
            Text = "Inno Setup / GitHub Updater Test",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(25, 25)
        };

        versionLabel.Text = $"Installed version: {GetInstalledVersion()}";
        versionLabel.AutoSize = true;
        versionLabel.Location = new Point(28, 75);

        updateButton.Text = "Check for Updates";
        updateButton.AutoSize = true;
        updateButton.Location = new Point(25, 110);
        updateButton.Click += async (_, _) => await CheckForUpdateAsync();

        logBox.Multiline = true;
        logBox.ReadOnly = true;
        logBox.ScrollBars = ScrollBars.Vertical;
        logBox.Location = new Point(25, 160);
        logBox.Size = new Size(550, 200);
        logBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right;

        Controls.AddRange([title, versionLabel, updateButton, logBox]);

        Log($"Application started. Version {GetInstalledVersion()}");
        Log($"GitHub repository: {GitHubOwner}/{GitHubRepo}");

        //InitializeComponent();
        Icon = new Icon(Path.Combine(Application.StartupPath, "green_icon.ico"));
    }

    private static string GetInstalledVersion()
    {
        return Assembly.GetExecutingAssembly()
            .GetName()
            .Version?
            .ToString(3) ?? "0.0.0";
    }

    private void Log(string message)
    {
        logBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        SuspendLayout();
        // 
        // MainForm
        // 
        ClientSize = new Size(282, 253);
        //Icon = (Icon)resources.GetObject("$this.Icon");
        
        Name = "MainForm";
        ResumeLayout(false);

    }

    private async Task CheckForUpdateAsync()
    {
        if (GitHubOwner == "nkuthalomakonco" ||
            GitHubRepo == "https://github.com/nkuthalomakonco/GitHubInnoUpdaterTest.git")
        {
            MessageBox.Show(
                "Edit GitHubOwner and GitHubRepo in MainForm.cs first.",
                "Configuration",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        updateButton.Enabled = false;

        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubInnoUpdaterTest/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

            var apiUrl =
                $"https://api.github.com/repos/{GitHubOwner}/{GitHubRepo}/releases/latest";

            Log("Checking GitHub for the latest release...");
            var json = await client.GetStringAsync(apiUrl);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var tag = root.GetProperty("tag_name").GetString() ?? "";
            var latestVersionText = tag.TrimStart('v', 'V');

            if (!Version.TryParse(latestVersionText, out var latestVersion))
                throw new InvalidOperationException(
                    $"GitHub tag '{tag}' is not a valid version.");

            var currentVersion =
                Assembly.GetExecutingAssembly().GetName().Version ??
                new Version(0, 0, 0);

            Log($"Installed: {currentVersion}");
            Log($"Latest:   {latestVersion}");

            if (latestVersion <= currentVersion)
            {
                Log("No update is available.");
                MessageBox.Show(
                    $"You already have the latest version ({currentVersion}).",
                    "No Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var assets = root.GetProperty("assets");

            string? downloadUrl = null;

            foreach (var asset in assets.EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString();

                if (string.Equals(name, InstallerAssetName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    downloadUrl = asset
                        .GetProperty("browser_download_url")
                        .GetString();
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(downloadUrl))
                throw new InvalidOperationException(
                    $"Release {tag} does not contain '{InstallerAssetName}'.");

            var answer = MessageBox.Show(
                $"Version {latestVersion} is available.\r\n\r\n" +
                "Download and install it now?",
                "Update Available",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (answer != DialogResult.Yes)
                return;

            var tempInstaller = Path.Combine(
                Path.GetTempPath(),
                InstallerAssetName);

            Log("Downloading installer...");
            await using (var stream =
                await client.GetStreamAsync(downloadUrl))
            await using (var file =
                File.Create(tempInstaller))
            {
                await stream.CopyToAsync(file);
            }

            Log($"Installer downloaded to: {tempInstaller}");

            Log("Starting Inno Setup installer...");

            Process.Start(new ProcessStartInfo
            {
                FileName = tempInstaller,
                Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART",
                UseShellExecute = true
            });

            Log("Closing application so the installer can update it.");
            await Task.Delay(500);

            Application.Exit();
        }
        catch (Exception ex)
        {
            Log($"ERROR: {ex.Message}");

            MessageBox.Show(
                ex.Message,
                "Update Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
                updateButton.Enabled = true;
        }
    }
}
