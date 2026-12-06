using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Halls;

public class InfoModel : PageModel
{
    public string? Hall { get; private set; }

    // Значення береться з сегмента маршруту {hall?}
    public void OnGet(string? hall)
    {
        if (!string.IsNullOrWhiteSpace(hall)) Hall = hall;
    }
}
