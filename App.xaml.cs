using System.Windows;
using NovaStrap.Services;

namespace NovaStrap;

public partial class App : Application
{
    public static SettingsService Settings { get; } = new();
    public static LocalizationService Localization { get; } = new();
}