namespace RUI.Reactivity;

/// <summary>
/// Interface base para todas las propiedades reactivas
/// </summary>
public interface IReactive
{
    /// <summary>
    /// Suscribirse a cambios (sin recibir valor inicial)
    /// </summary>
    IDisposable Subscribe(Action callback);
}

/// <summary>
/// Interface para propiedades reactivas tipadas
/// </summary>
public interface IReactive<T> : IReactive
{
    /// <summary>
    /// Valor actual (getter solamente)
    /// </summary>
    T Value { get; }

    /// <summary>
    /// Suscribirse con callback tipado
    /// </summary>
    IDisposable Subscribe(Action<T> callback);
}

/// <summary>
/// Interface para propiedades reactivas mutables
/// </summary>
public interface IMutableReactive<T> : IReactive<T>
{
    /// <summary>
    /// Valor actual (getter y setter)
    /// </summary>
    new T Value { get; set; }
}

/// <summary>
/// Contexto de reacción para tracking de dependencias
/// </summary>
public static class ReactionContext
{
    [ThreadStatic]
    private static Stack<HashSet<IReactive>>? _dependencyStack;

    internal static void EnterTracking(HashSet<IReactive> dependencies)
    {
        _dependencyStack ??= new();
        _dependencyStack.Push(dependencies);
    }

    internal static void ExitTracking()
    {
        _dependencyStack?.Pop();
    }

    internal static void TrackDependency(IReactive reactive)
    {
        if (_dependencyStack?.Count > 0)
        {
            _dependencyStack.Peek().Add(reactive);
        }
    }
}
