using System.Windows.Controls;

namespace NovaStrap.Pages;

public partial class PlaceholderPage : Page
{
    public PlaceholderPage(string section)
    {
        InitializeComponent();
        var l = App.Localization;
        PageTitle.Text = section;
        PageDescription.Text = l.Language == "ru" ? "Настройки раздела " + section + "." : section + " configuration.";
        InfoText.Text = l.Get("page_hint");
    }
}