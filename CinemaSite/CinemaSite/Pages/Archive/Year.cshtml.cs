using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Archive;

public class YearModel : PageModel
{
    public int Year { get; private set; }

    public void OnGet(int year) => Year = year;
}
