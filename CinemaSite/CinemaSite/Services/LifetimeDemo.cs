namespace CinemaSite.Services;

/// <summary>Демонстрація часу життя сервісів: кожен екземпляр має власний короткий Id.</summary>
public interface IOperation { string Id { get; } }
public interface ITransientOperation : IOperation { }
public interface IScopedOperation : IOperation { }
public interface ISingletonOperation : IOperation { }

public class Operation : ITransientOperation, IScopedOperation, ISingletonOperation
{
    public string Id { get; } = Guid.NewGuid().ToString()[..8];
}

/// <summary>Проміжний сервіс: отримує ті самі залежності, щоб порівняти їх зі сторінкою.</summary>
public class OperationReporter
{
    public ITransientOperation Transient { get; }
    public IScopedOperation Scoped { get; }
    public ISingletonOperation Singleton { get; }
    public OperationReporter(ITransientOperation t, IScopedOperation s, ISingletonOperation g)
    { Transient = t; Scoped = s; Singleton = g; }
}
