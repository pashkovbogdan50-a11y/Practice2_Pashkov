using System.Text;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

public class IndexModel : PageModel
{
    public List<Screening> Screenings { get; set; } = new();

    /// <summary>Рядок пошуку за назвою фільму (з рядка запиту ?Search=...).</summary>
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    // Підсумки, обчислені засобами LINQ
    public int TotalFreeSeats { get; private set; }
    public decimal AveragePrice { get; private set; }
    public int SoldOutCount { get; private set; }

    public void OnGet(bool empty = false)
    {
        Screenings = empty ? new() : Filtered();
        TotalFreeSeats = Screenings.Sum(s => s.FreeSeats);
        AveragePrice = Screenings.Any() ? Screenings.Average(s => s.TicketPrice) : 0m;
        SoldOutCount = Screenings.Count(s => s.IsSoldOut);
    }

    private List<Screening> Filtered()
    {
        var list = ScreeningStore.GetAll();
        if (!string.IsNullOrWhiteSpace(Search))
            list = list.Where(s => s.MovieTitle.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        return list;
    }

    // Іменований обробник видалення: POST /Screenings?handler=Delete&id=5
    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = ScreeningStore.Remove(id) ? "Сеанс видалено." : "Сеанс не знайдено.";
        return RedirectToPage();
    }

    // Експорт у CSV: GET /Screenings?handler=Export
    public IActionResult OnGetExport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Фільм;Зала;Дата і час;Ціна;Вільні місця;3D");
        foreach (var s in Filtered())
            sb.AppendLine($"{s.Id};{s.MovieTitle};{s.HallName};{s.StartTime:dd.MM.yyyy HH:mm};{s.TicketPrice:F2};{s.FreeSeats};{(s.Is3D ? "так" : "ні")}");
        // UTF-8 з BOM, щоб Excel правильно показав кирилицю
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "screenings.csv");
    }
}
