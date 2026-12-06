using CinemaSite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Data;

/// <summary>Ініціалізатор: застосовує міграції і додає дані, якщо таблиці порожні.</summary>
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        db.Database.Migrate();

        if (!db.Halls.Any())
        {
            db.Halls.AddRange(
                new Hall { Name = "Зала 1 (IMAX)", Seats = 220, Is3D = true },
                new Hall { Name = "Зала 2", Seats = 120, Is3D = true },
                new Hall { Name = "Зала 3 (VIP)", Seats = 24 },
                new Hall { Name = "Зала 4", Seats = 80 });
            db.SaveChanges();
        }

        if (!db.Screenings.Any())
        {
            var hall = db.Halls.OrderBy(h => h.Id).First();
            var start = DateTime.Today.AddDays(1).AddHours(18);
            db.Screenings.AddRange(
                new Screening { MovieTitle = "Демонстраційний сеанс 1", HallId = hall.Id, StartTime = start, TicketPrice = 150, FreeSeats = 100 },
                new Screening { MovieTitle = "Демонстраційний сеанс 2", HallId = hall.Id, StartTime = start.AddHours(3), TicketPrice = 180, FreeSeats = 100 });
            db.SaveChanges();
        }
    }

    /// <summary>Ролі та обліковий запис адміністратора. E-mail і пароль беруться з конфігурації
    /// (секрети користувача: dotnet user-secrets set "AdminUser:Password" "..."), у Git їх немає.</summary>
    public static async Task SeedIdentityAsync(IServiceProvider sp, IConfiguration config, ILogger log)
    {
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var r in new[] { "Admin", "User" })
            if (!await roles.RoleExistsAsync(r))
                await roles.CreateAsync(new IdentityRole(r));

        var email = config["AdminUser:Email"];
        var password = config["AdminUser:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            log.LogWarning("AdminUser:Email/Password не задано – адміністратора не створено (див. README).");
            return;
        }
        var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var res = await users.CreateAsync(admin, password);
            if (!res.Succeeded)
            {
                log.LogError("Не вдалося створити адміністратора: {Errors}", string.Join("; ", res.Errors.Select(e => e.Description)));
                return;
            }
            log.LogInformation("Створено адміністратора {Email}", email);
        }
        if (!await users.IsInRoleAsync(admin, "Admin"))
            await users.AddToRoleAsync(admin, "Admin");
    }
}
