namespace NovaStrap.Services;

public sealed class LocalizationService
{
    public string Language { get; set; } = "ru";

    private static readonly Dictionary<string, (string Ru, string En)> Text = new()
    {
        ["app_title"] = ("NovaStrap Настройки", "NovaStrap Settings"),
        ["core"] = ("ОСНОВНОЕ", "CORE"),
        ["configuration"] = ("КОНФИГУРАЦИЯ", "CONFIGURATION"),
        ["integrations"] = ("Интеграции", "Integrations"),
        ["deployment"] = ("Развёртывание", "Deployment"),
        ["appearance"] = ("Внешний вид", "Appearance"),
        ["browser"] = ("Браузер", "Browser"),
        ["flags_settings"] = ("Настройки FastFlags", "FastFlag Settings"),
        ["flags_editor"] = ("Редактор FastFlags", "FastFlag Editor"),
        ["shortcuts"] = ("Горячие клавиши", "Shortcuts"),
        ["global"] = ("Общие настройки", "Global"),
        ["mods"] = ("Модификации", "Mods"),
        ["news"] = ("Новости", "News"),
        ["settings"] = ("Настройки", "Settings"),
        ["activity_title"] = ("Отслеживание активности", "Activity tracking"),
        ["activity"] = ("Включить отслеживание активности", "Enable activity tracking"),
        ["activity_desc"] = ("Позволяет NovaStrap определять, в какой режим Roblox вы играете.", "Allows NovaStrap to detect what Roblox game you're playing."),
        ["server"] = ("Местоположение сервера", "Server location"),
        ["server_desc"] = ("Показывает примерное местоположение игрового сервера.", "Shows the approximate location of the game server."),
        ["logs"] = ("Журнал игроков и сообщений", "Player and Message logs"),
        ["logs_desc"] = ("Показывает события подключения игроков и сообщения чата.", "Shows player join/leave events and chat messages."),
        ["close_desktop"] = ("Не возвращаться в приложение", "Don't return to desktop app"),
        ["close_desc"] = ("Закрывает клиент Roblox после выхода из игры.", "Closes Roblox Player after leaving a game."),
        ["music"] = ("Музыкальный плеер", "Music Player"),
        ["music_desc"] = ("Управление музыкой из лаунчера.", "Manage music from the launcher."),
        ["discord"] = ("Discord Rich Presence", "Discord Rich Presence"),
        ["discord_desc"] = ("Показывает ваш игровой статус в Discord.", "Displays your Roblox activity in Discord."),
        ["save_launch"] = ("Сохранить и запустить", "Save and Launch"),
        ["save"] = ("Сохранить", "Save"),
        ["close"] = ("Закрыть", "Close"),
        ["test_mode"] = ("Тестовый режим", "Test mode"),
        ["page_hint"] = ("Раздел готовится к реализации.", "This section is planned for implementation."),
        ["language"] = ("Язык интерфейса", "Interface language"),
        ["russian"] = ("Русский", "Russian"),
        ["english"] = ("Английский", "English"),
        ["accent"] = ("Акцентный цвет", "Accent color")
    };

    public string Get(string key)
    {
        if (!Text.TryGetValue(key, out var value)) return key;
        return Language == "en" ? value.En : value.Ru;
    }
}