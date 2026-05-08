using CoffeeLoyaltyApp.Data;
using CoffeeLoyaltyApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeLoyaltyApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest req)
    {
        if (_db.Users.Any(u => u.Email == req.Email))
            return BadRequest(new { error = "Email already registered" });

        var user = new User
        {
            Email = req.Email,
            PasswordHash = Models.User.HashPassword(req.Password),
            CoffeesCount = 0,
            FreeCoffees = 0
        };
        _db.Users.Add(user);
        _db.SaveChanges();
        return Ok(new { success = true });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        var hash = Models.User.HashPassword(req.Password);
        var user = _db.Users.FirstOrDefault(u => u.Email == req.Email && u.PasswordHash == hash);
        if (user == null) return Unauthorized(new { error = "Invalid credentials" });

        user.AuthToken = Guid.NewGuid().ToString();
        _db.SaveChanges();
        Response.Cookies.Append("AuthToken", user.AuthToken, new CookieOptions { HttpOnly = true });
        return Ok(new { success = true });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var token = Request.Cookies["AuthToken"];
        if (!string.IsNullOrEmpty(token))
        {
            var user = _db.Users.FirstOrDefault(u => u.AuthToken == token);
            if (user != null)
            {
                user.AuthToken = null;
                _db.SaveChanges();
            }
        }
        Response.Cookies.Delete("AuthToken");
        return Ok(new { success = true });
    }

    public record RegisterRequest(string Email, string Password);
    public record LoginRequest(string Email, string Password);
}
