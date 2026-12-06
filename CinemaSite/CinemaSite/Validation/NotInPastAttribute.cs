using System.ComponentModel.DataAnnotations;

namespace CinemaSite.Validation;

/// <summary>
/// Власний атрибут валідації: дата не може бути в минулому.
/// Перевіряється лише на сервері: бібліотека jQuery Validation про нього не знає,
/// бо атрибут не додає до поля атрибутів data-val-*. Для клієнтської перевірки
/// потрібно реалізувати IClientModelValidator і написати JS-адаптер.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class NotInPastAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is DateTime dt && dt < DateTime.Now)
            return new ValidationResult(FormatErrorMessage(context.DisplayName), new[] { context.MemberName! });
        return ValidationResult.Success;
    }
}
