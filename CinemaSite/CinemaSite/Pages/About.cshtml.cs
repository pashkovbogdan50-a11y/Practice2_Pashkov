using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages;

public class AboutModel : PageModel
{
    public string ServerTime { get; private set; } = "";

    public void OnGet()
    {
        // Час формується на сервері під час кожного GET-запиту
        ServerTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}
