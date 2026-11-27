using Avalonia.Controls;
using Avalonia.Interactivity;
namespace HelpDesk.Views;
public partial class TicketCreateWindow : Window
{
    public TicketCreateWindow() => InitializeComponent();
    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
