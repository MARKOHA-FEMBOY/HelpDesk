using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
namespace HelpDesk.Views;
public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();
    private async void Create_Click(object? sender, RoutedEventArgs e) => await new TicketCreateWindow().ShowDialog(this);
    private async void Edit_Click(object? sender, RoutedEventArgs e) => await new TicketEditWindow().ShowDialog(this);
    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        var login = new LoginWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = login;
        login.Show();
        Close();
    }
}
