using System.ComponentModel.DataAnnotations;

namespace CinemaSite.Models;

/// <summary>Зала кінотеатру – довідкова сутність («один»).</summary>
public class Hall
{
    public int Id { get; set; }

    [Display(Name = "Назва зали")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "{0}: від {2} до {1} символів.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Кількість місць")]
    [Range(10, 500, ErrorMessage = "{0}: від {1} до {2}.")]
    public int Seats { get; set; }

    [Display(Name = "Підтримка 3D")]
    public bool Is3D { get; set; }

    /// <summary>Сеанси, що проходять у цій залі (сторона «багато»).</summary>
    public List<Screening> Screenings { get; set; } = new();
}
