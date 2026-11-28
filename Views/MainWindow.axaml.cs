using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using HelpDesk.Models;
using HelpDesk.Helpers;
using HelpDesk.Data;
using Microsoft.Data.SqlClient;
namespace HelpDesk.Views;
public partial class MainWindow : Window
{
    private List<Ticket> tickets = new();
    private bool ready;
    private bool connected;
    public MainWindow()
    {
        InitializeComponent();
        LoadData();
        ShowCurrentUser();
        ApplyRolePermissions();
    }
    private void ShowCurrentUser()
    {
        var user = UserSession.CurrentUser;
        CurrentUserTextBlock.Text = user is null ? "Нет пользователя" : $"{user.FullName} | {user.RoleName}";
    }
    private void ApplyRolePermissions() => DeleteButton.IsEnabled = UserSession.IsAdmin;
    private void LoadData()
    {
        ready = false;
        try
        {
            Database.TestConnection();
            var statuses = TicketRepository.LoadStatuses();
            var selected = StatusComboBox.SelectedItem as string ?? "Все";
            tickets = TicketRepository.LoadTickets();
            var names = new[] { "Все" }.Concat(statuses.Select(s => s.Name)).ToArray();
            StatusComboBox.ItemsSource = names;
            StatusComboBox.SelectedItem = names.Contains(selected) ? selected : "Все";
            connected = true;
        }
        catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
        {
            connected = false;
            tickets = new List<Ticket>();
            StatusComboBox.ItemsSource = new[] { "Все" };
            StatusComboBox.SelectedIndex = 0;
            TicketsDataGrid.ItemsSource = tickets;
            CountText.Text = "Ошибка подключения к SQL Server: " + ex.Message;
            Console.Error.WriteLine(CountText.Text);
        }
        finally { ready = true; }
        if (connected) RefreshTickets();
    }
    private void RefreshTickets()
    {
        if (!ready || !connected) return;
        string query = (SearchTextBox.Text ?? "").Trim();
        string status = StatusComboBox.SelectedItem as string ?? "Все";
        var filtered = tickets.Where(t => (status == "Все" || t.Status == status) &&
            (t.Description.Contains(query, StringComparison.OrdinalIgnoreCase) || t.Category.Contains(query, StringComparison.OrdinalIgnoreCase) || t.Status.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();
        TicketsDataGrid.ItemsSource = filtered;
        CountText.Text = $"Показано заявок: {filtered.Count} из {tickets.Count} | SQL Server подключён";
    }
    private void Search_Click(object? sender, RoutedEventArgs e) => RefreshTickets();
    private void Reload_Click(object? sender, RoutedEventArgs e) => LoadData();
    private void Filter_Changed(object? sender, SelectionChangedEventArgs e) => RefreshTickets();
    private void Reset_Click(object? sender, RoutedEventArgs e) { SearchTextBox.Text = ""; StatusComboBox.SelectedIndex = 0; RefreshTickets(); }
    private async void Create_Click(object? sender, RoutedEventArgs e)
    {
        if (!connected) { await Dialogs.Message(this, "База данных", "Нет подключения к SQL Server"); return; }
        var ticket = await new TicketCreateWindow().ShowDialog<Ticket?>(this);
        if (ticket is null) return;
        await Dialogs.Message(this, "Учебный режим", "Поля проверены. Запись в SQL Server будет реализована в следующей работе.");
    }
    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (TicketsDataGrid.SelectedItem is not Ticket t) { await Dialogs.Message(this, "Редактирование", "Выберите заявку в таблице"); return; }
        var edited = await new TicketEditWindow(t).ShowDialog<Ticket?>(this);
        if (edited is null) return;
        await Dialogs.Message(this, "Учебный режим", "Поля проверены. Изменение данных SQL Server пока не выполняется.");
    }
    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (!UserSession.IsAdmin) { await Dialogs.Message(this, "Доступ", "Удаление доступно только администратору"); return; }
        if (TicketsDataGrid.SelectedItem is not Ticket t) { await Dialogs.Message(this, "Удаление", "Выберите заявку в таблице"); return; }
        await Dialogs.Message(this, "Удаление", "Удаление записей из SQL Server пока не реализовано");
    }
    private async void Logout_Click(object? sender, RoutedEventArgs e)
    {
        if (!await Dialogs.Confirm(this, "Выход", "Выйти из системы?")) return;
        UserSession.Clear();
        var login = new LoginWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = login;
        login.Show(); Close();
    }
}
