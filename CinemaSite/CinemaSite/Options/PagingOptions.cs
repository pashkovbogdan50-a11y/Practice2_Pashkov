namespace CinemaSite.Options;

/// <summary>Налаштування пагінації (секція "Paging" в appsettings.json).</summary>
public class PagingOptions
{
    public const string Section = "Paging";
    public int DefaultPageSize { get; set; } = 10;
    // Без значення за замовчуванням: прив'язка конфігурації ДОПИСУЄ елементи до наявного масиву,
    // тож { 5, 10, 20 } тут + [5, 10, 20] з appsettings дали б шість кнопок.
    public int[] AllowedPageSizes { get; set; } = Array.Empty<int>();

    public int[] SizesOrDefault => AllowedPageSizes.Length > 0 ? AllowedPageSizes.Distinct().Order().ToArray() : new[] { 5, 10, 20 };
}
