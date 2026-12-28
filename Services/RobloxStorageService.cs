using System.Diagnostics;
using System.IO;

namespace NovaStrap.Services;

public static class RobloxStorageService
{
    public static string DefaultRobloxPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox");

    public static string GetConfiguredPath()
    {
        var configured = App.Settings.Current.RobloxInstallDirectory;
        return string.IsNullOrWhiteSpace(configured) ? DefaultRobloxPath : Path.GetFullPath(configured);
    }

    /// <summary>
    /// Redirects Roblox's expected %LOCALAPPDATA%\Roblox path to the chosen folder.
    /// Roblox's own installer continues using its standard path; Windows junction routing
    /// makes the actual files land in the selected folder.
    /// </summary>
    public static void PrepareInstallLocation()
    {
        string standard = DefaultRobloxPath;
        string target = GetConfiguredPath();

        if (PathsEqual(standard, target))
        {
            Directory.CreateDirectory(standard);
            return;
        }

        string? parent = Path.GetDirectoryName(target);
        if (string.IsNullOrWhiteSpace(parent))
            throw new InvalidOperationException("The selected Roblox folder path is invalid.");

        Directory.CreateDirectory(parent);
        Directory.CreateDirectory(target);

        if (Directory.Exists(standard))
        {
            var standardInfo = new DirectoryInfo(standard);
            if ((standardInfo.Attributes & FileAttributes.ReparsePoint) != 0)
            {
                string? currentTarget = standardInfo.LinkTarget;
                if (!string.IsNullOrWhiteSpace(currentTarget))
                {
                    string resolved = Path.GetFullPath(Path.Combine(
                        standardInfo.Parent?.FullName ?? parent, currentTarget));
                    if (PathsEqual(resolved, target))
                        return;

                    // Preserve existing Roblox data when changing the configured destination.
                    CopyDirectory(resolved, target);
                }
                Directory.Delete(standard);
            }
            else
            {
                // Move existing installation data safely: copy first, retain the original
                // as a backup, then replace the old path with a junction.
                CopyDirectory(standard, target);
                string backup = standard + ".novastrap-backup-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                Directory.Move(standard, backup);
            }
        }

        CreateJunction(standard, target);
    }

    private static void CreateJunction(string linkPath, string targetPath)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            UseShellExecute = false,
            CreateNoWindow = true,
            ArgumentList = { "/c", "mklink", "/J", linkPath, targetPath }
        };
        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Could not start Windows junction command.");
        process.WaitForExit();

        if (process.ExitCode != 0 || !Directory.Exists(linkPath))
            throw new InvalidOperationException(
                "Windows could not create the Roblox folder junction. Close Roblox and try again. " +
                "The original files, if any, were preserved.");
    }

    private static void CopyDirectory(string source, string destination)
    {
        if (!Directory.Exists(source)) return;
        Directory.CreateDirectory(destination);

        foreach (string directory in Directory.GetDirectories(source))
        {
            string target = Path.Combine(destination, Path.GetFileName(directory));
            CopyDirectory(directory, target);
        }

        foreach (string file in Directory.GetFiles(source))
        {
            string target = Path.Combine(destination, Path.GetFileName(file));
            if (!File.Exists(target))
                File.Copy(file, target, overwrite: false);
        }
    }

    private static bool PathsEqual(string left, string right)
    {
        string a = Path.TrimEndingDirectorySeparator(Path.GetFullPath(left));
        string b = Path.TrimEndingDirectorySeparator(Path.GetFullPath(right));
        return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }
}
