using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages;

/// <summary>Порівнюємо Id екземплярів: сторінка і OperationReporter отримують залежності окремо.</summary>
public class LifetimeModel : PageModel
{
    public ITransientOperation Transient { get; }
    public IScopedOperation Scoped { get; }
    public ISingletonOperation Singleton { get; }
    public OperationReporter Reporter { get; }

    public LifetimeModel(ITransientOperation t, IScopedOperation s, ISingletonOperation g, OperationReporter r)
    { Transient = t; Scoped = s; Singleton = g; Reporter = r; }
}
