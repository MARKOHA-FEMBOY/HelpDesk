using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using HelpDesk.Models;
namespace HelpDesk.Views;
public partial class MainWindow : Window
{
    private readonly List<Ticket> tickets = new()
    {
        new() { Id=1, Category="Сеть", Description="Нет доступа в интернет", Priority="Высокий", Status="Новая" },
        new() { Id=2, Category="Программное обеспечение", Description="Не запускается Word", Priority="Средний", Status="В работе" },
        new() { Id=3, Category="Периферия", Description="Не печатает принтер", Priority="Средний", Status="Выполнена" },
        new() { Id=4, Category="Оборудование", Description="Не включается компьютер", Priority="Высокий", Status="Новая" },
        new() { Id=5, Category="Учётная запись", Description="Не удаётся войти в систему", Priority="Низкий", Status="Отклонена" },
        new() { Id=6, Category="Периферия", Description="Принтер заминает бумагу", Priority="Средний", Status="В работе" }
    };
    private int nextId = 7;
    private bool ready;
    public MainWindow()
    {
        InitializeComponent();
        StatusComboBox.ItemsSource = new[] { "Все", "Новая", "В работе", "Выполнена", "Отклонена" };
        StatusComboBox.SelectedIndex = 0;
        ready = true;
        RefreshTickets();
    }
    private void RefreshTickets()
    {
        if (!ready) return;
        string query = (SearchTextBox.Text ?? "").Trim();
        string status = StatusComboBox.SelectedItem as string ?? "Все";
        var filtered = tickets.Where(t => (status == "Все" || t.Status == status) &&
            (t.Description.Contains(query, StringComparison.OrdinalIgnoreCase) || t.Category.Contains(query, StringComparison.OrdinalIgnoreCase) || t.Status.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();
        TicketsDataGrid.ItemsSource = filtered;
        CountText.Text = $"Показано заявок: {filtered.Count} из {tickets.Count}";
    }
    private void Search_Click(object? sender, RoutedEventArgs e) => RefreshTickets();
    private void Filter_Changed(object? sender, SelectionChangedEventArgs e) => RefreshTickets();
    private void Reset_Click(object? sender, RoutedEventArgs e) { SearchTextBox.Text = ""; StatusComboBox.SelectedIndex = 0; RefreshTickets(); }
    private async void Create_Click(object? sender, RoutedEventArgs e)
    {
        var ticket = await new TicketCreateWindow().ShowDialog<Ticket?>(this);
        if (ticket is null) return;
        ticket.Id = nextId++; tickets.Add(ticket); Reset_Click(null, e);
    }
    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (TicketsDataGrid.SelectedItem is not Ticket t) { await Dialogs.Message(this, "Редактирование", "Выберите заявку в таблице"); return; }
        var edited = await new TicketEditWindow(t).ShowDialog<Ticket?>(this);
        if (edited is null) return;
        tickets[tickets.IndexOf(t)] = edited; RefreshTickets();
    }
    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (TicketsDataGrid.SelectedItem is not Ticket t) { await Dialogs.Message(this, "Удаление", "Выберите заявку в таблице"); return; }
        if (await Dialogs.Confirm(this, "Удаление", $"Удалить тестовую заявку №{t.Id}?")) { tickets.Remove(t); RefreshTickets(); }
    }
    private async void Logout_Click(object? sender, RoutedEventArgs e)
    {
        if (!await Dialogs.Confirm(this, "Выход", "Выйти из системы?")) return;
        var login = new LoginWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = login;
        login.Show(); Close();
    }
}
