using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Halls;

public class IndexModel : PageModel
{
    private readonly IHallService _halls;
    public IndexModel(IHallService halls) => _halls = halls;

    public List<HallSummary> Rows { get; private set; } = new();

    public async Task OnGetAsync() => Rows = await _halls.GetSummariesAsync();
}
