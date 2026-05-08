using System.Security.Cryptography;
using System.Text;

namespace CoffeeLoyaltyApp.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? AuthToken { get; set; }
    public int CoffeesCount { get; set; }
    public int FreeCoffees { get; set; }

    public static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
