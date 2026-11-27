using Avalonia.Controls;
using Avalonia.Interactivity;
using HelpDesk.Models;
namespace HelpDesk.Views;
public partial class TicketCreateWindow : Window
{
    internal static readonly string[] Categories = { "Оборудование", "Программное обеспечение", "Сеть", "Учётная запись", "Периферия", "Другое" };
    internal static readonly string[] Priorities = { "Низкий", "Средний", "Высокий" };
    public TicketCreateWindow()
    {
        InitializeComponent(); CategoryComboBox.ItemsSource = Categories; PriorityComboBox.ItemsSource = Priorities; PriorityComboBox.SelectedIndex = 1;
    }
    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem is not string category) { ErrorText.Text = "Выберите категорию"; return; }
        if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text)) { ErrorText.Text = "Введите описание заявки"; return; }
        if (PriorityComboBox.SelectedItem is not string priority) { ErrorText.Text = "Выберите приоритет"; return; }
        Close(new Ticket { Category=category, Description=DescriptionTextBox.Text.Trim(), Priority=priority, Status="Новая" });
    }
    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}
