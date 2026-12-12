using ECommerce.Client.Models;

namespace ECommerce.Client.Services;

/// <summary>
/// Demo authentication. In production the same login form posts to
/// POST /api/auth/login on the ASP.NET Core Web API, which returns a JWT;
/// the role claim then decides whether the Admin Dashboard is shown.
/// Demo accounts:
///   admin@shop.dk / admin123  (administrator)
///   user@shop.dk  / user123   (customer)
/// </summary>
public class AuthService
{
    public UserAccount? CurrentUser { get; private set; }
    public bool IsAdmin => CurrentUser?.IsAdmin == true;
    public event Action? Changed;

    public bool Login(string email, string password)
    {
        CurrentUser = (email.Trim().ToLowerInvariant(), password) switch
        {
            ("admin@shop.dk", "admin123") => new UserAccount(email, "Admin", true),
            ("user@shop.dk", "user123") => new UserAccount(email, "Customer", false),
            _ => null,
        };
        Changed?.Invoke();
        return CurrentUser is not null;
    }

    public void Logout()
    {
        CurrentUser = null;
        Changed?.Invoke();
    }
}
