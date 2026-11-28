using System.Data;
using Microsoft.Data.SqlClient;
using HelpDesk.Data;
using HelpDesk.Models;
using HelpDesk.Helpers;
namespace HelpDesk.Services;
public class AuthService
{
    public User? Authenticate(string login, string password)
    {
        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(@"SELECT u.Id,u.Login,u.FullName,u.RoleId,r.Name,u.IsActive,u.PasswordHash
            FROM dbo.Users u JOIN dbo.Roles r ON r.Id=u.RoleId WHERE u.Login=@Login", connection);
        command.Parameters.Add("@Login", SqlDbType.NVarChar, 50).Value = login;
        using var reader = command.ExecuteReader();
        if (!reader.Read() || !reader.GetBoolean(5) || !PasswordHasher.VerifyPassword(password, reader.GetString(6))) return null;
        return new User { Id=reader.GetInt32(0), Login=reader.GetString(1), FullName=reader.GetString(2), RoleId=reader.GetInt32(3), RoleName=reader.GetString(4), IsActive=true };
    }
}
