namespace CinemaSite.Models;

/// <summary>Сеанс кінотеатру (варіант 14).</summary>
public class Screening
{
    public int Id { get; set; }

    /// <summary>Назва фільму.</summary>
    public string MovieTitle { get; set; } = string.Empty;

    /// <summary>Назва зали (у день 6 стане зовнішнім ключем).</summary>
    public string HallName { get; set; } = string.Empty;

    /// <summary>Дата й час початку сеансу.</summary>
    public DateTime StartTime { get; set; }

    /// <summary>Ціна квитка, грн.</summary>
    public decimal TicketPrice { get; set; }

    /// <summary>Кількість вільних місць.</summary>
    public int FreeSeats { get; set; }

    /// <summary>Чи показують у форматі 3D.</summary>
    public bool Is3D { get; set; }

    /// <summary>Правило варіанта: FreeSeats = 0 – «Аншлаг».</summary>
    public bool IsSoldOut => FreeSeats == 0;
}
