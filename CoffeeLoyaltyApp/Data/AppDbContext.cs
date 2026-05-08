using CoffeeLoyaltyApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeLoyaltyApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    public void Seed()
    {
        if (!Users.Any(u => u.Email == "testmail@testing.com"))
        {
            var user = new User
            {
                Email = "testmail@testing.com",
                PasswordHash = User.HashPassword("Test123"),
                CoffeesCount = 0,
                FreeCoffees = 0
            };
            Users.Add(user);
            SaveChanges();
        }
    }
}
