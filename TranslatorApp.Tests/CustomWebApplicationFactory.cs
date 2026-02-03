using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using TranslatorApp;
using Microsoft.Extensions.Hosting;

[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram>
    where TProgram : class
{
    private readonly string _dbName = Guid.NewGuid().ToString();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test"); // ez a sor legyen a builder elején
        Environment.SetEnvironmentVariable("JWT_SECRET", "x2sP7uKd9tAqL5vN3rJqB9yW6fZcX8mL0kWbRpHdUsVtQgYcJzNhFbTrQeLsMzPwK");
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            SeedTestData(db);
        }

        return host;
    }

    private void SeedTestData(AppDbContext db)
    {
        // Teszt felhasználók hozzáadása az adatbázishoz
        var password = "Test123!";
        using var hmac = new HMACSHA512();

        var testUser = new User
        {
            Email = "test@example.com",
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password)),
            PasswordSalt = hmac.Key,
            Role = "User"
        };

        if (!db.Users.Any(u => u.Email == testUser.Email))
        {
            db.Users.Add(testUser);
            db.SaveChanges();
        }

        var adminPassword = "Admin123!";
        using var hmacAdmin = new HMACSHA512();

        var adminUser = new User
        {
            Email = "admin@example.com",
            PasswordHash = hmacAdmin.ComputeHash(Encoding.UTF8.GetBytes(adminPassword)),
            PasswordSalt = hmacAdmin.Key,
            Role = "Admin"
        };

        if (!db.Users.Any(u => u.Email == adminUser.Email))
        {
            db.Users.Add(adminUser);
            db.SaveChanges();
        }
    }
}