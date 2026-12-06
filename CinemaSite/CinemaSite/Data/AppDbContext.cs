using CinemaSite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Data;

// IdentityDbContext додає таблиці AspNetUsers, AspNetRoles, AspNetUserRoles тощо
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Screening> Screenings => Set<Screening>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Обов'язково: налаштування таблиць Identity
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Booking>(e =>
        {
            // Видалили сеанс – його бронювання теж видаляються
            e.HasOne(b => b.Screening).WithMany().HasForeignKey(b => b.ScreeningId).OnDelete(DeleteBehavior.Cascade);
            // Зв'язок з користувачем Identity (без навігаційної властивості)
            e.HasOne<IdentityUser>().WithMany().HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(b => b.UserId);
        });

        modelBuilder.Entity<Screening>(e =>
        {
            // Зв'язок «один до багатьох»: заборона видалення зали, у якій є сеанси
            e.HasOne(s => s.Hall)
             .WithMany(h => h.Screenings)
             .HasForeignKey(s => s.HallId)
             .OnDelete(DeleteBehavior.Restrict);

            // Унікальний складений індекс варіанта 14: зала + час початку
            e.HasIndex(s => new { s.HallId, s.StartTime }).IsUnique();

            // Для вже наявних рядків значення CreatedAt заповнить SQL Server
            e.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");
        });

        modelBuilder.Entity<Hall>().HasIndex(h => h.Name).IsUnique();

        // Початкові дані (дати фіксовані: у HasData не можна використовувати DateTime.Now)
        modelBuilder.Entity<Hall>().HasData(
            new Hall { Id = 1, Name = "Зала 1 (IMAX)", Seats = 220, Is3D = true },
            new Hall { Id = 2, Name = "Зала 2", Seats = 120, Is3D = true },
            new Hall { Id = 3, Name = "Зала 3 (VIP)", Seats = 24, Is3D = false },
            new Hall { Id = 4, Name = "Зала 4", Seats = 80, Is3D = false });

        var d = new DateTime(2026, 12, 10);
        modelBuilder.Entity<Screening>().HasData(
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 1, MovieTitle = "Дюна: Частина друга", HallId = 1, StartTime = d.AddHours(18).AddMinutes(30), TicketPrice = 320m, FreeSeats = 0 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 2, MovieTitle = "Мавка. Справжній міф", HallId = 2, StartTime = d.AddHours(12), TicketPrice = 150m, FreeSeats = 47 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 3, MovieTitle = "Оппенгеймер", HallId = 3, StartTime = d.AddHours(20).AddMinutes(15), TicketPrice = 450m, FreeSeats = 6 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 4, MovieTitle = "Головоломка 2", HallId = 2, StartTime = d.AddDays(1).AddHours(10), TicketPrice = 135.5m, FreeSeats = 82 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 5, MovieTitle = "Довбуш", HallId = 1, StartTime = d.AddDays(1).AddHours(19), TicketPrice = 280m, FreeSeats = 0 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 6, MovieTitle = "Інтерстеллар", HallId = 4, StartTime = d.AddDays(2).AddHours(21), TicketPrice = 199.99m, FreeSeats = 15 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 7, MovieTitle = "Аватар: Шлях води", HallId = 1, StartTime = d.AddDays(3).AddHours(16).AddMinutes(45), TicketPrice = 350m, FreeSeats = 112 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 8, MovieTitle = "Мавка. Справжній міф", HallId = 2, StartTime = d.AddDays(3).AddHours(11), TicketPrice = 140m, FreeSeats = 64 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 9, MovieTitle = "Оппенгеймер", HallId = 1, StartTime = d.AddDays(4).AddHours(20), TicketPrice = 300m, FreeSeats = 150 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 10, MovieTitle = "Таємне життя домашніх тварин", HallId = 4, StartTime = d.AddDays(4).AddHours(13), TicketPrice = 110m, FreeSeats = 40 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 11, MovieTitle = "Дюна: Частина друга", HallId = 3, StartTime = d.AddDays(5).AddHours(21), TicketPrice = 480m, FreeSeats = 2 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 12, MovieTitle = "Головоломка 2", HallId = 2, StartTime = d.AddDays(5).AddHours(15), TicketPrice = 135m, FreeSeats = 90 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 13, MovieTitle = "Довбуш", HallId = 4, StartTime = d.AddDays(6).AddHours(18), TicketPrice = 180m, FreeSeats = 33 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 14, MovieTitle = "Інтерстеллар", HallId = 1, StartTime = d.AddDays(7).AddHours(19).AddMinutes(30), TicketPrice = 260m, FreeSeats = 0 },
            new Screening { CreatedAt = new DateTime(2026, 12, 1), Id = 15, MovieTitle = "Аватар: Шлях води", HallId = 2, StartTime = d.AddDays(8).AddHours(17), TicketPrice = 220m, FreeSeats = 75 });
    }
}
