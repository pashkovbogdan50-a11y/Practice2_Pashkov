using Microsoft.AspNetCore.Identity;

namespace CinemaSite.Infrastructure;

/// <summary>Повідомлення Identity українською (реєстрація, вимоги до пароля).</summary>
public class UkrainianIdentityErrorDescriber : IdentityErrorDescriber
{
    private static IdentityError E(string code, string text) => new() { Code = code, Description = text };
    public override IdentityError PasswordTooShort(int length) => E(nameof(PasswordTooShort), $"Пароль має містити щонайменше {length} символів.");
    public override IdentityError PasswordRequiresDigit() => E(nameof(PasswordRequiresDigit), "Пароль має містити хоча б одну цифру.");
    public override IdentityError PasswordRequiresUpper() => E(nameof(PasswordRequiresUpper), "Пароль має містити хоча б одну велику літеру (A–Z).");
    public override IdentityError PasswordRequiresLower() => E(nameof(PasswordRequiresLower), "Пароль має містити хоча б одну малу літеру (a–z).");
    public override IdentityError PasswordRequiresNonAlphanumeric() => E(nameof(PasswordRequiresNonAlphanumeric), "Пароль має містити спецсимвол.");
    public override IdentityError DuplicateUserName(string userName) => E(nameof(DuplicateUserName), $"Користувач «{userName}» уже зареєстрований.");
    public override IdentityError DuplicateEmail(string email) => E(nameof(DuplicateEmail), $"E-mail «{email}» уже використовується.");
    public override IdentityError InvalidEmail(string? email) => E(nameof(InvalidEmail), $"E-mail «{email}» некоректний.");
    public override IdentityError InvalidUserName(string? userName) => E(nameof(InvalidUserName), $"Ім'я користувача «{userName}» некоректне.");
    public override IdentityError PasswordMismatch() => E(nameof(PasswordMismatch), "Неправильний пароль.");
    public override IdentityError UserAlreadyInRole(string role) => E(nameof(UserAlreadyInRole), $"Користувач уже має роль «{role}».");
}
