using System.ComponentModel.DataAnnotations;
using CinemaSite.Validation;

namespace CinemaSite.Models;

/// <summary>Сеанс кінотеатру (варіант 14).</summary>
public class Screening
{
    public int Id { get; set; }

    [Display(Name = "Назва фільму")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "{0}: від {2} до {1} символів.")]
    public string MovieTitle { get; set; } = string.Empty;

    [Display(Name = "Зала")]
    [Required(ErrorMessage = "Оберіть значення поля «{0}».")]
    public string HallName { get; set; } = string.Empty;

    [Display(Name = "Дата і час")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [DataType(DataType.DateTime)]
    [NotInPast(ErrorMessage = "{0} не може бути в минулому.")]
    public DateTime StartTime { get; set; }

    [Display(Name = "Ціна квитка, грн")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(typeof(decimal), "50", "1000", ErrorMessage = "{0}: від {1} до {2}.")]
    public decimal TicketPrice { get; set; }

    [Display(Name = "Вільних місць")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(0, 500, ErrorMessage = "{0}: від {1} до {2}.")]
    public int FreeSeats { get; set; }

    [Display(Name = "Формат 3D")]
    public bool Is3D { get; set; }

    /// <summary>Правило варіанта: FreeSeats = 0 – «Аншлаг».</summary>
    public bool IsSoldOut => FreeSeats == 0;
}
