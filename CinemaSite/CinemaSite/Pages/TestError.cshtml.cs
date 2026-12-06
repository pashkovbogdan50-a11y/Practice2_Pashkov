using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages;

// Тестова сторінка: навмисно генерує виняток, щоб порівняти Development і Production
public class TestErrorModel : PageModel
{
    public void OnGet() => throw new Exception("Тест");
}
