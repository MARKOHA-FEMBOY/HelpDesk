using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using HelpDesk.Services;
namespace HelpDesk.Views;
public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();
    private async void Login_Click(object? sender, RoutedEventArgs e)
    {
        if (!new AuthService().Authenticate(LoginBox.Text, PasswordBox.Text))
        {
            ErrorText.Text = "Неверный логин или пароль";
            return;
        }
        var message = new Window { Title = "Авторизация", Width = 300, Height = 150, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        var button = new Button { Content = "ОК" };
        button.Click += (_, _) => message.Close();
        message.Content = new StackPanel { Margin = new Thickness(20), Spacing = 15, Children = { new TextBlock { Text = "Вход выполнен успешно" }, button } };
        await message.ShowDialog(this);
        var main = new MainWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = main;
        main.Show();
        Close();
    }
}
