namespace CinemaSite.Options;

/// <summary>Налаштування пагінації (секція "Paging" в appsettings.json).</summary>
public class PagingOptions
{
    public const string Section = "Paging";
    public int DefaultPageSize { get; set; } = 10;
    public int[] AllowedPageSizes { get; set; } = { 5, 10, 20 };
}
