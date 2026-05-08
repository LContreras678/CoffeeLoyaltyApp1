using CoffeeLoyaltyApp.Data;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeLoyaltyApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }

    private Models.User? GetCurrentUser()
    {
        var token = Request.Cookies["AuthToken"];
        if (string.IsNullOrEmpty(token)) return null;
        return _db.Users.FirstOrDefault(u => u.AuthToken == token);
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        var user = GetCurrentUser();
        if (user == null) return Unauthorized();
        return Ok(new { email = user.Email, coffees = user.CoffeesCount, freeCoffees = user.FreeCoffees });
    }

    [HttpPost("purchase")]
    public IActionResult Purchase()
    {
        var user = GetCurrentUser();
        if (user == null) return Unauthorized();

        user.CoffeesCount += 1;
        if (user.CoffeesCount >= 10)
        {
            user.FreeCoffees += 1;
            user.CoffeesCount = 0;
        }
        _db.SaveChanges();
        return Ok(new { coffees = user.CoffeesCount, freeCoffees = user.FreeCoffees });
    }

    [HttpGet("qrcode")]
    public IActionResult QrCode()
    {
        // Placeholder - return empty 1x1 PNG
        byte[] png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        return File(png, "image/png");
    }
}
