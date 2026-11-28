using System;
using Microsoft.Data.SqlClient;
using HelpDesk.Helpers;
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
        UserSession.Clear();
        try
        {
            var login = LoginBox.Text.Trim();
            if (login.Length > 50) { ErrorText.Text = "Неверный логин или пароль"; return; }
            var user = new AuthService().Authenticate(login, PasswordBox.Text);
            if (user is null) { ErrorText.Text = "Неверный логин или пароль либо учётная запись отключена"; return; }
            UserSession.Start(user);
        }
        catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
        { ErrorText.Text = "Ошибка подключения к SQL Server: " + ex.Message; return; }
        await Dialogs.Message(this, "Авторизация", "Вход выполнен успешно");
        PasswordBox.Text = "";
        var main = new MainWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = main;
        main.Show(); Close();
    }
}
