using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using NovaStrap.Pages;
using NovaStrap.Services;

namespace NovaStrap;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, Func<Page>> _pages;
    public MainWindow()
    {
        InitializeComponent();
        App.Localization.Language = App.Settings.Current.Language;
        TestModeCheck.IsChecked = App.Settings.Current.TestMode;
        _pages = new()
        {
            ["Integrations"] = () => new IntegrationsPage(),
            ["Deployment"] = () => new PlaceholderPage("Deployment"),
            ["Appearance"] = () => new PlaceholderPage("Appearance"),
            ["Browser"] = () => new PlaceholderPage("Browser"),
            ["FastFlag Settings"] = () => new PlaceholderPage("FastFlag Settings"),
            ["FastFlag Editor"] = () => new PlaceholderPage("FastFlag Editor"),
            ["Shortcuts"] = () => new PlaceholderPage("Shortcuts"),
            ["Global"] = () => new PlaceholderPage("Global"),
            ["Mods"] = () => new PlaceholderPage("Mods"),
            ["News"] = () => new PlaceholderPage("News"),
            ["Settings"] = () => new SettingsPage()
        };
        Navigate("Integrations");
    }
    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string page }) Navigate(page);
    }
    private void Navigate(string page)
    {
        if (_pages.TryGetValue(page, out var factory)) ContentFrame.Navigate(factory());
    }
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (SearchBox.Text == "Search..." || string.IsNullOrWhiteSpace(SearchBox.Text)) return;
        var match = _pages.Keys.FirstOrDefault(k => k.Contains(SearchBox.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (match != null) Navigate(match);
    }
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        App.Settings.Current.TestMode = TestModeCheck.IsChecked == true;
        App.Settings.Save();
        MessageBox.Show(App.Localization.Language == "ru" ? "Настройки сохранены." : "Settings saved.", "NovaStrap");
    }
    private async void InstallRoblox_Click(object sender, RoutedEventArgs e)
    {
        await InstallRobloxAsync();
    }

    private async Task InstallRobloxAsync()
    {
        try
        {
            RobloxStorageService.PrepareInstallLocation();
        }
        catch (Exception ex)
        {
            MessageBox.Show((App.Localization.Language == "ru"
                ? "Не удалось подготовить выбранную папку Roblox:\n"
                : "Could not prepare the selected Roblox folder:\n") + ex.Message,
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string versionsPath = Path.Combine(local, "Roblox", "Versions");
        if (Directory.Exists(versionsPath) &&
            Directory.GetDirectories(versionsPath).Any(d => File.Exists(Path.Combine(d, "RobloxPlayerBeta.exe"))))
        {
            MessageBox.Show(App.Localization.Language == "ru"
                ? "Roblox Player уже установлен."
                : "Roblox Player is already installed.",
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        Directory.CreateDirectory(downloads);
        string[] knownNames = { "RobloxPlayerInstaller.exe", "RobloxPlayerLauncher.exe" };

        MessageBox.Show(
            App.Localization.Language == "ru"
                ? "Сейчас откроется официальная страница Roblox. Нажми Download / Install Roblox. NovaStrap найдёт загруженный установщик, проверит цифровую подпись Roblox и запустит установку автоматически."
                : "The official Roblox page will open. Click Download / Install Roblox. NovaStrap will detect the downloaded installer, verify its Roblox digital signature, and run it automatically.",
            "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Information);

        Process.Start(new ProcessStartInfo("https://www.roblox.com/download") { UseShellExecute = true });

        var deadline = DateTime.UtcNow.AddMinutes(5);
        string? installer = null;
        while (DateTime.UtcNow < deadline)
        {
            installer = knownNames
                .Select(n => Path.Combine(downloads, n))
                .Where(File.Exists)
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();

            if (installer is not null)
            {
                // Wait until the browser has finished writing the executable.
                try
                {
                    using var stream = new FileStream(installer, FileMode.Open, FileAccess.Read, FileShare.None);
                    if (stream.Length > 0) break;
                }
                catch (IOException)
                {
                    installer = null;
                }
            }

            await Task.Delay(1000);
        }

        if (installer is null || !File.Exists(installer))
        {
            MessageBox.Show(App.Localization.Language == "ru"
                ? "Установщик не найден в папке Загрузки. Скачай Roblox с открытой официальной страницы и повтори попытку."
                : "Installer was not found in Downloads. Download Roblox from the official page and try again.",
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            // Verify the Authenticode signature with Windows before executing the downloaded EXE.
            string escapedPath = installer.Replace("'", "''");
            string command = "$s = Get-AuthenticodeSignature -LiteralPath '" + escapedPath +
                "'; if ($s.Status -ne 'Valid' -or $null -eq $s.SignerCertificate -or " +
                "$s.SignerCertificate.Subject -notmatch 'Roblox') { exit 1 }";
            var verifyInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"" + command.Replace("\"", "\\\"") + "\"",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (var verify = Process.Start(verifyInfo))
            {
                verify?.WaitForExit();
                if (verify is null || verify.ExitCode != 0)
                    throw new InvalidOperationException("Windows could not verify a valid Roblox Authenticode signature.");
            }

            var installProcess = Process.Start(new ProcessStartInfo(installer) { UseShellExecute = true });
            if (installProcess is null)
                throw new InvalidOperationException("Windows could not start the Roblox installer.");

            MessageBox.Show(App.Localization.Language == "ru"
                ? "Установщик Roblox запущен. Заверши установку в появившемся окне. После этого вернись в NovaStrap и нажми Save and Launch."
                : "Roblox installer started. Complete installation in its window, then return to NovaStrap and click Save and Launch.",
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show((App.Localization.Language == "ru"
                ? "Не удалось проверить или запустить установщик:\n"
                : "Could not verify or start the installer:\n") + ex.Message,
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void SaveLaunch_Click(object sender, RoutedEventArgs e)
    {
        App.Settings.Current.TestMode = TestModeCheck.IsChecked == true;
        App.Settings.Save();

        try
        {
            RobloxStorageService.PrepareInstallLocation();
        }
        catch (Exception ex)
        {
            MessageBox.Show((App.Localization.Language == "ru"
                ? "Не удалось подготовить папку Roblox:\n"
                : "Could not prepare the Roblox folder:\n") + ex.Message,
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        string versionsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Roblox", "Versions");

        if (!Directory.Exists(versionsPath))
        {
            await InstallRobloxAsync();
            return;
        }

        string? playerPath = Directory.GetDirectories(versionsPath)
            .Select(folder => Path.Combine(folder, "RobloxPlayerBeta.exe"))
            .Where(File.Exists)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();

        if (playerPath is null)
        {
            MessageBox.Show(App.Localization.Language == "ru"
                ? "RobloxPlayerBeta.exe не найден. Запусти Roblox один раз через официальный сайт, чтобы установить клиент."
                : "RobloxPlayerBeta.exe was not found. Launch Roblox once from the official website to install the client.",
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var splash = new SplashWindow { Owner = this };
        splash.Show();

        try
        {
            // Launch the installed Roblox client executable directly.
            // Passing the launch URI as an argument bypasses the Windows protocol
            // association, so another launcher (for example Voidstrap) is not opened.
            var startInfo = new ProcessStartInfo
            {
                FileName = playerPath,
                WorkingDirectory = Path.GetDirectoryName(playerPath)!,
                UseShellExecute = false
            };
            startInfo.ArgumentList.Add("roblox-player:1+launchmode:app");

            Process? process = Process.Start(startInfo);
            if (process is null)
                throw new InvalidOperationException("Windows did not create the Roblox process.");

            splash.AttachProcess(process);
            await Task.Delay(100);
        }
        catch (Exception ex)
        {
            splash.Close();
            MessageBox.Show((App.Localization.Language == "ru"
                ? "Не удалось запустить Roblox напрямую:\n"
                : "Could not launch Roblox directly:\n") + ex.Message,
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void TestMode_Changed(object sender, RoutedEventArgs e)
    {
        if (!IsInitialized) return;
        App.Settings.Current.TestMode = TestModeCheck.IsChecked == true;
        App.Settings.Save();
    }
    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Maximize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}