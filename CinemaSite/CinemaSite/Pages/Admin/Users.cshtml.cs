using CinemaSite.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Admin;

// Папка /Admin захищена конвенцією AuthorizeFolder("/Admin", "AdminOnly")
public class UsersModel : PageModel
{
    private readonly UserManager<IdentityUser> _users;
    private readonly IBookingService _bookings;
    public UsersModel(UserManager<IdentityUser> users, IBookingService bookings) { _users = users; _bookings = bookings; }

    public record Row(string Email, string Roles, bool Locked, int Failed, int Seats);
    public List<Row> Rows { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var seats = await _bookings.CountByUserAsync();
        foreach (var u in await _users.Users.OrderBy(u => u.Email).ToListAsync())
        {
            var roles = await _users.GetRolesAsync(u);
            Rows.Add(new Row(u.Email ?? u.UserName ?? "?", string.Join(", ", roles),
                u.LockoutEnd > DateTimeOffset.Now, u.AccessFailedCount, seats.GetValueOrDefault(u.Id)));
        }
    }
}
