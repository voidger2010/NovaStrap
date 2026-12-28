using System.IO;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Controls;
using NovaStrap.Services;

namespace NovaStrap.Pages;

public partial class SettingsPage : Page
{
    private bool _initializing = true;

    public SettingsPage()
    {
        InitializeComponent();
        var lang = App.Settings.Current.Language;
        LanguageBox.SelectedIndex = lang == "en" ? 1 : 0;
        var accent = App.Settings.Current.Accent;
        AccentBox.SelectedIndex = accent switch { "#70A7FF" => 1, "#65D6A3" => 2, "#F28BA8" => 3, _ => 0 };
        UpdateRobloxPathText();
        ApplyTexts();
        _initializing = false;
    }

    private void ApplyTexts()
    {
        var l = App.Localization;
        bool ru = l.Language == "ru";
        TitleText.Text = l.Get("settings");
        SubtitleText.Text = ru ? "Настройте NovaStrap под себя." : "Customize NovaStrap to your preference.";
        LanguageLabel.Text = l.Get("language");
        AccentLabel.Text = l.Get("accent");
        RobloxFolderTitle.Text = ru ? "Папка установки Roblox" : "Roblox installation folder";
        RobloxFolderDescription.Text = ru
            ? "Выберите диск и папку, в которой NovaStrap будет хранить файлы Roblox."
            : "Choose the drive and folder where NovaStrap will store Roblox files.";
        BrowseRobloxFolderButton.Content = ru ? "Выбрать папку..." : "Choose folder...";
        RobloxFolderNote.Text = ru
            ? "NovaStrap создаст внутри выбранной папки каталог Roblox. Связь Windows Junction позволит официальному установщику Roblox записывать файлы в выбранное место."
            : "NovaStrap creates a Roblox folder inside the selected location. A Windows junction lets the official Roblox installer write files there.";
        ApplyButton.Content = ru ? "Применить" : "Apply";
    }

    private void UpdateRobloxPathText()
    {
        string path = App.Settings.Current.RobloxInstallDirectory;
        RobloxPathText.Text = string.IsNullOrWhiteSpace(path)
            ? (App.Localization.Language == "ru"
                ? "Стандартная папка Windows: " + RobloxStorageService.DefaultRobloxPath
                : "Windows default folder: " + RobloxStorageService.DefaultRobloxPath)
            : path;
    }

    private void Language_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || LanguageBox.SelectedItem is not ComboBoxItem item || item.Tag is not string lang) return;
        App.Settings.Current.Language = lang;
        App.Localization.Language = lang;
        App.Settings.Save();
        ApplyTexts();
        UpdateRobloxPathText();
    }

    private void BrowseRobloxFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = App.Localization.Language == "ru"
                ? "Выберите место для папки NovaStrap\\Roblox"
                : "Choose a location for the NovaStrap\\Roblox folder",
            Multiselect = false
        };

        if (dialog.ShowDialog() != true || string.IsNullOrWhiteSpace(dialog.FolderName))
            return;

        string chosenRoot = Path.Combine(dialog.FolderName, "NovaStrap", "Roblox");
        try
        {
            Directory.CreateDirectory(chosenRoot);
            App.Settings.Current.RobloxInstallDirectory = chosenRoot;
            App.Settings.Save();
            UpdateRobloxPathText();

            MessageBox.Show(App.Localization.Language == "ru"
                ? "Папка создана и сохранена. При следующей установке Roblox его файлы будут направлены в неё."
                : "Folder created and saved. The next Roblox installation will be routed to this folder.",
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show((App.Localization.Language == "ru"
                ? "Не удалось создать папку:\n"
                : "Could not create the folder:\n") + ex.Message,
                "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        if (AccentBox.SelectedItem is ComboBoxItem item && item.Tag is string color)
            App.Settings.Current.Accent = color;
        App.Settings.Save();
        MessageBox.Show(App.Localization.Language == "ru"
            ? "Настройки сохранены."
            : "Settings saved.",
            "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}