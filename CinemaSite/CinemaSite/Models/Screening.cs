using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CinemaSite.Validation;

namespace CinemaSite.Models;

/// <summary>Сеанс кінотеатру – основна сутність («багато»).</summary>
public class Screening
{
    public int Id { get; set; }

    [Display(Name = "Назва фільму")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "{0}: від {2} до {1} символів.")]
    public string MovieTitle { get; set; } = string.Empty;

    [Display(Name = "Дата і час")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
    [NotInPast(ErrorMessage = "{0} не може бути в минулому.")]
    public DateTime StartTime { get; set; }

    [Display(Name = "Ціна квитка, грн")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(typeof(decimal), "50", "1000", ErrorMessage = "{0}: від {1} до {2}.")]
    [Column(TypeName = "decimal(18,2)")]
    [DisplayFormat(DataFormatString = "{0:N2} грн")]
    public decimal TicketPrice { get; set; }

    [Display(Name = "Вільних місць")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(0, 500, ErrorMessage = "{0}: від {1} до {2}.")]
    public int FreeSeats { get; set; }

    /// <summary>Зовнішній ключ на залу.</summary>
    [Display(Name = "Зала")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть залу.")]
    public int HallId { get; set; }

    /// <summary>Навігаційна властивість (може бути null, якщо зала не завантажена).</summary>
    [Display(Name = "Зала")]
    public Hall? Hall { get; set; }

    /// <summary>Коли запис створено (друга міграція AddCreatedAt).</summary>
    [Display(Name = "Створено")]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Маркер версії рядка (rowversion) для оптимістичної конкуренції:
    /// SQL Server змінює його при кожному UPDATE, EF Core додає його у WHERE.</summary>
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    /// <summary>Правило варіанта: FreeSeats = 0 – «Аншлаг».</summary>
    [NotMapped]
    public bool IsSoldOut => FreeSeats == 0;
}
