namespace CinemaSite.Services;

/// <summary>Результат операції сервісу: успіх або текст помилки (без винятків для бізнес-правил).</summary>
public record ServiceResult(bool Ok, string? Error = null, string? Field = null)
{
    public static ServiceResult Success() => new(true);
    public static ServiceResult Fail(string error, string? field = null) => new(false, error, field);
}

/// <summary>Результат збереження з перевіркою конкуренції.</summary>
public enum SaveOutcome { Saved, Conflict, Deleted, DbError }
