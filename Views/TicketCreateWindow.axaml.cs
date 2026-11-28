using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HelpDesk.Models;
using HelpDesk.Data;
using Microsoft.Data.SqlClient;
namespace HelpDesk.Views;
public partial class TicketCreateWindow : Window
{
    public TicketCreateWindow()
    {
        InitializeComponent();
        try
        {
            CategoryComboBox.ItemsSource = TicketRepository.LoadCategories();
            PriorityComboBox.ItemsSource = TicketRepository.LoadPriorities();
            CategoryComboBox.SelectedIndex = 0; PriorityComboBox.SelectedIndex = 1;
        }
        catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
        { ErrorText.Text = "Ошибка загрузки справочников: " + ex.Message; SaveButton.IsEnabled = false; }
    }
    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem is not LookupItem category) { ErrorText.Text = "Выберите категорию"; return; }
        if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text)) { ErrorText.Text = "Введите описание заявки"; return; }
        if (PriorityComboBox.SelectedItem is not LookupItem priority) { ErrorText.Text = "Выберите приоритет"; return; }
        Close(new Ticket { CategoryId=category.Id, Category=category.Name, Description=DescriptionTextBox.Text.Trim(), PriorityId=priority.Id, Priority=priority.Name, Status="Новая" });
    }
    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}
