using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
namespace HelpDesk.Views;
internal static class Dialogs
{
    private static Window Create(string title, string text, bool confirm)
    {
        var w = new Window { Title = title, Width = 390, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        var yes = new Button { Content = confirm ? "Да" : "OK" };
        yes.Click += (_, _) => w.Close(true);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(yes);
        if (confirm) { var no = new Button { Content = "Нет" }; no.Click += (_, _) => w.Close(false); buttons.Children.Add(no); }
        w.Content = new StackPanel { Margin = new Thickness(24), Spacing = 20, Children = { new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap }, buttons } };
        return w;
    }
    public static Task<bool> Confirm(Window owner, string title, string text) => Create(title, text, true).ShowDialog<bool>(owner);
    public static Task Message(Window owner, string title, string text) => Create(title, text, false).ShowDialog(owner);
}
