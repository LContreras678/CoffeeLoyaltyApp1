using CoffeeLoyaltyApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeLoyaltyApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    public void Seed()
    {
        if (!Users.Any(u => u.Email == "luicacoustic@gmail.com"))
        {
            var user = new User
            {
                Email = "luicacoustic@gmail.com",
                PasswordHash = User.HashPassword("KeepFort345"),
                CoffeesCount = 0,
                FreeCoffees = 0
            };
            Users.Add(user);
            SaveChanges();
        }
    }
}
