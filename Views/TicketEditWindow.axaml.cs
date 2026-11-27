using Avalonia.Controls;
using Avalonia.Interactivity;
using HelpDesk.Models;
namespace HelpDesk.Views;
public partial class TicketEditWindow : Window
{
    private readonly Ticket original;
    public TicketEditWindow() : this(new Ticket()) { }
    public TicketEditWindow(Ticket ticket)
    {
        original = ticket; InitializeComponent();
        TicketNumber.Text = $"Заявка №{ticket.Id}";
        CategoryComboBox.ItemsSource = TicketCreateWindow.Categories; CategoryComboBox.SelectedItem = ticket.Category;
        PriorityComboBox.ItemsSource = TicketCreateWindow.Priorities; PriorityComboBox.SelectedItem = ticket.Priority;
        StatusComboBox.ItemsSource = new[] { "Новая", "В работе", "Выполнена", "Отклонена" }; StatusComboBox.SelectedItem = ticket.Status;
        DescriptionTextBox.Text = ticket.Description;
    }
    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text)) { ErrorText.Text = "Введите описание заявки"; return; }
        if (CategoryComboBox.SelectedItem is not string category || PriorityComboBox.SelectedItem is not string priority || StatusComboBox.SelectedItem is not string status) { ErrorText.Text = "Заполните все поля"; return; }
        Close(new Ticket { Id=original.Id, CreatedAt=original.CreatedAt, Category=category, Description=DescriptionTextBox.Text.Trim(), Priority=priority, Status=status });
    }
    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}
