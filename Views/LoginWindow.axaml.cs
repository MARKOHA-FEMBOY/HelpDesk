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
        ErrorText.Text = "";
        if (string.IsNullOrWhiteSpace(LoginBox.Text)) { ErrorText.Text = "Введите логин"; return; }
        if (string.IsNullOrWhiteSpace(PasswordBox.Text)) { ErrorText.Text = "Введите пароль"; return; }
        if (!new AuthService().Authenticate(LoginBox.Text, PasswordBox.Text)) { ErrorText.Text = "Неверный логин или пароль"; return; }
        await Dialogs.Message(this, "Авторизация", "Вход выполнен успешно");
        var main = new MainWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = main;
        main.Show(); Close();
    }
}
