namespace CinemaSite.Options;

/// <summary>Параметр варіанта 14 (секція "Cinema" в appsettings.json).</summary>
public class CinemaOptions
{
    public const string Section = "Cinema";
    /// <summary>За скільки хвилин до початку сеансу закривається продаж квитків.</summary>
    public int SalesCloseMinutes { get; set; } = 30;
}
