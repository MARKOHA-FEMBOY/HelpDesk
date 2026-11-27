namespace HelpDesk.Services;
public class AuthService
{
    // Temporary credentials for practical work 7 only.
    public bool Authenticate(string? login, string? password) => login == "admin" && password == "12345";
}
