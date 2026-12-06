using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages;

/// <summary>Сторінка для кодів 4xx/5xx (UseStatusCodePagesWithReExecute).</summary>
public class StatusCodeModel : PageModel
{
    private readonly ILogger<StatusCodeModel> _log;
    public StatusCodeModel(ILogger<StatusCodeModel> log) => _log = log;

    public int Code { get; private set; }
    public string? OriginalPath { get; private set; }

    public void OnGet(int code)
    {
        Code = code;
        // Звідки прийшов користувач: ReExecute зберігає початковий шлях у цій ознаці
        OriginalPath = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
        _log.LogWarning("Код {Code} для шляху {Path}", code, OriginalPath);
    }

    public (string Title, string Text) Message => Code switch
    {
        404 => ("Сторінку не знайдено", "Можливо, сеанс уже видалено або в адресі помилка."),
        400 => ("Некоректний запит", "Сервер не зміг обробити запит. Оновіть сторінку і спробуйте ще раз."),
        403 => ("Доступ заборонено", "У вас немає прав для перегляду цієї сторінки."),
        _   => ("Щось пішло не так", "Спробуйте повторити дію пізніше."),
    };
}
