using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HelpDesk.Models;
namespace HelpDesk.Data;
public sealed record LookupItem(int Id, string Name)
{
    public override string ToString() => Name;
}
public static class TicketRepository
{
    public static List<Ticket> LoadTickets()
    {
        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(@"SELECT t.Id,t.UserId,t.CategoryId,t.PriorityId,t.StatusId,t.AssignedUserId,
            t.Description,c.Name,p.Name,s.Name,t.CreatedAt FROM dbo.Tickets t
            JOIN dbo.Categories c ON c.Id=t.CategoryId
            JOIN dbo.Priorities p ON p.Id=t.PriorityId
            JOIN dbo.Statuses s ON s.Id=t.StatusId ORDER BY t.Id DESC", connection);
        using var reader = command.ExecuteReader();
        var result = new List<Ticket>();
        while (reader.Read()) result.Add(new Ticket {
            Id=reader.GetInt32(0), UserId=reader.GetInt32(1), CategoryId=reader.GetInt32(2),
            PriorityId=reader.GetInt32(3), StatusId=reader.GetInt32(4),
            AssignedUserId=reader.GetValue(5)==DBNull.Value ? null : reader.GetInt32(5),
            Description=reader.GetString(6), Category=reader.GetString(7), Priority=reader.GetString(8),
            Status=reader.GetString(9), CreatedAt=reader.GetDateTime(10)
        });
        return result;
    }
    private static List<LookupItem> LoadLookup(string sql)
    {
        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var items = new List<LookupItem>();
        while (reader.Read()) items.Add(new LookupItem(reader.GetInt32(0), reader.GetString(1)));
        return items;
    }
    public static List<LookupItem> LoadCategories() => LoadLookup("SELECT Id,Name FROM dbo.Categories ORDER BY Id");
    public static List<LookupItem> LoadPriorities() => LoadLookup("SELECT Id,Name FROM dbo.Priorities ORDER BY SortOrder");
    public static List<LookupItem> LoadStatuses() => LoadLookup("SELECT Id,Name FROM dbo.Statuses ORDER BY Id");
}
