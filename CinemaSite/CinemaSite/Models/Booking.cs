using System.ComponentModel.DataAnnotations;

namespace CinemaSite.Models;

/// <summary>Бронювання місць користувачем на сеанс (сторінка «Мої квитки»).</summary>
public class Booking
{
    public int Id { get; set; }

    public int ScreeningId { get; set; }
    public Screening? Screening { get; set; }

    /// <summary>Id користувача з таблиці AspNetUsers (Identity).</summary>
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Display(Name = "Кількість місць")]
    [Range(1, 10, ErrorMessage = "{0}: від {1} до {2}.")]
    public int Seats { get; set; } = 1;

    [Display(Name = "Заброньовано")]
    public DateTime CreatedAt { get; set; }
}
