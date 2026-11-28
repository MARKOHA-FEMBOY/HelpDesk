using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HelpDesk.Models;
using HelpDesk.Data;
using Microsoft.Data.SqlClient;
namespace HelpDesk.Views;
public partial class TicketEditWindow : Window
{
    private readonly Ticket original;
    public TicketEditWindow() : this(new Ticket()) { }
    public TicketEditWindow(Ticket ticket)
    {
        original = ticket; InitializeComponent();
        TicketNumber.Text = $"Заявка №{ticket.Id}";
        DescriptionTextBox.Text = ticket.Description;
        try
        {
            var categories = TicketRepository.LoadCategories();
            var priorities = TicketRepository.LoadPriorities();
            var statuses = TicketRepository.LoadStatuses();
            CategoryComboBox.ItemsSource = categories; CategoryComboBox.SelectedItem = categories.FirstOrDefault(x => x.Id == ticket.CategoryId);
            PriorityComboBox.ItemsSource = priorities; PriorityComboBox.SelectedItem = priorities.FirstOrDefault(x => x.Id == ticket.PriorityId);
            StatusComboBox.ItemsSource = statuses; StatusComboBox.SelectedItem = statuses.FirstOrDefault(x => x.Id == ticket.StatusId);
        }
        catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
        { ErrorText.Text = "Ошибка загрузки справочников: " + ex.Message; SaveButton.IsEnabled = false; }
    }
    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text)) { ErrorText.Text = "Введите описание заявки"; return; }
        if (CategoryComboBox.SelectedItem is not LookupItem category || PriorityComboBox.SelectedItem is not LookupItem priority || StatusComboBox.SelectedItem is not LookupItem status) { ErrorText.Text = "Заполните все поля"; return; }
        Close(new Ticket { Id=original.Id, UserId=original.UserId, AssignedUserId=original.AssignedUserId, CreatedAt=original.CreatedAt, CategoryId=category.Id, Category=category.Name, Description=DescriptionTextBox.Text.Trim(), PriorityId=priority.Id, Priority=priority.Name, StatusId=status.Id, Status=status.Name });
    }
    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}
