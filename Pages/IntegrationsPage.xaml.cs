using System.Windows;
using System.Windows.Controls;

namespace NovaStrap.Pages;

public partial class IntegrationsPage : Page
{
    private bool _loading = true;

    public IntegrationsPage()
    {
        InitializeComponent();
        var s = App.Settings.Current;
        ActivityToggle.IsChecked = s.ActivityTracking;
        ServerToggle.IsChecked = s.ServerLocation;
        LogsToggle.IsChecked = s.PlayerLogs;
        CloseToggle.IsChecked = s.CloseToDesktop;
        ApplyLanguage();
        _loading = false;
    }

    private void ApplyLanguage()
    {
        var l = App.Localization;
        TitleText.Text = l.Get("integrations");
        SubtitleText.Text = l.Language == "ru" ? "Настройте дополнительные функции NovaStrap для Roblox." : "Configure additional functionality to go alongside Roblox.";
        ActivityHeader.Text = l.Get("activity_title");
        ActivityLabel.Text = l.Get("activity");
        ActivityDesc.Text = l.Get("activity_desc");
        ServerLabel.Text = l.Get("server");
        ServerDesc.Text = l.Get("server_desc");
        LogsLabel.Text = l.Get("logs");
        LogsDesc.Text = l.Get("logs_desc");
        CloseLabel.Text = l.Get("close_desktop");
        CloseDesc.Text = l.Get("close_desc");
        MusicLabel.Text = l.Get("music");
        MusicDesc.Text = l.Get("music_desc");
        DiscordHeader.Text = l.Get("discord");
        DiscordDesc.Text = l.Get("discord_desc");
    }

    private void ToggleChanged(object sender, RoutedEventArgs e)
    {
        if (_loading) return;
        var s = App.Settings.Current;
        s.ActivityTracking = ActivityToggle.IsChecked == true;
        s.ServerLocation = ServerToggle.IsChecked == true;
        s.PlayerLogs = LogsToggle.IsChecked == true;
        s.CloseToDesktop = CloseToggle.IsChecked == true;
        App.Settings.Save();
    }

    private void Music_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(App.Localization.Language == "ru" ? "Музыкальный плеер будет добавлен позже." : "The music player will be added in a future version.",
            "NovaStrap", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}