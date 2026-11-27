using Avalonia.Controls;
using Avalonia.Interactivity;
namespace HelpDesk.Views;
public partial class TicketEditWindow : Window
{
    public TicketEditWindow() => InitializeComponent();
    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
