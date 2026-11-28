using System;
using Microsoft.Data.SqlClient;
namespace HelpDesk.Data;
public static class Database
{
    public static SqlConnection GetConnection()
    {
        var password = Environment.GetEnvironmentVariable("HELPDESK_SQL_PASSWORD");
        if (string.IsNullOrEmpty(password)) throw new InvalidOperationException("Запустите приложение через run-helpdesk.sh и введите пароль SQL Server");
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = "127.0.0.1,1433",
            InitialCatalog = Environment.GetEnvironmentVariable("HELPDESK_SQL_DATABASE") ?? "HelpDesk_Student",
            UserID = "sa", Password = password, Encrypt = true,
            TrustServerCertificate = true, ConnectTimeout = 4, ConnectRetryCount = 0
        };
        return new SqlConnection(builder.ConnectionString);
    }
    public static void TestConnection()
    {
        using var connection = GetConnection();
        connection.Open();
        using var command = new SqlCommand("SELECT DB_NAME()", connection);
        Console.WriteLine($"SQL Server connected: {command.ExecuteScalar()}");
    }
}
