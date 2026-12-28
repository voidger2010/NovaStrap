using System.IO;
using System.Text.Json;
using NovaStrap.Models;

namespace NovaStrap.Services;

public sealed class SettingsService
{
    private readonly string _folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NovaStrap");
    private string FilePath => Path.Combine(_folder, "settings.json");

    public AppSettings Current { get; private set; } = new();

    public SettingsService()
    {
        Load();
    }

    public void Load()
    {
        try
        {
            Directory.CreateDirectory(_folder);
            if (File.Exists(FilePath))
                Current = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new();
        }
        catch
        {
            Current = new();
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(Current,
            new JsonSerializerOptions { WriteIndented = true }));
    }
}