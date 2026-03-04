namespace RUI.Reactivity;

/// <summary>
/// Propiedad reactiva que notifica cambios automáticamente.
/// Cuando cambia el valor, ejecuta todos los callbacks suscritos.
/// </summary>
public class Observable<T> : IMutableReactive<T>
{
    private T _value;
    private readonly List<Action<T>> _subscribers = new();
    private readonly List<Action> _simpleSubscribers = new();
    private Func<T, bool>? _validator;
    private Action<T>? _onBeforeChange;
    private Action<T>? _onAfterChange;
    private Action? _onChangeUI;

    public T Value
    {
        get
        {
            ReactionContext.TrackDependency(this);
            return _value;
        }
        set => SetValue(value);
    }

    public Observable(T initialValue)
    {
        _value = initialValue;
    }

    /// <summary>
    /// Establece un validador que debe retornar true si el valor es válido.
    /// Si retorna false, el cambio se rechaza.
    /// </summary>
    public Observable<T> SetValidator(Func<T, bool> validator)
    {
        _validator = validator;
        return this;
    }

    /// <summary>
    /// Callback ejecutado ANTES de cambiar el valor
    /// </summary>
    public Observable<T> OnBeforeChange(Action<T> callback)
    {
        _onBeforeChange = callback;
        return this;
    }

    /// <summary>
    /// Callback ejecutado DESPUÉS de cambiar el valor
    /// </summary>
    public Observable<T> OnAfterChange(Action<T> callback)
    {
        _onAfterChange = callback;
        return this;
    }

    /// <summary>
    /// Establece acción a ejecutar para invalidar UI (por defecto hace nada)
    /// Se llama automáticamente cuando el valor cambia
    /// </summary>
    public Observable<T> SetUIInvalidationAction(Action action)
    {
        _onChangeUI = action;
        return this;
    }

    private void SetValue(T newValue)
    {
        // Validar si existe validador
        if (_validator != null && !_validator(newValue))
        {
            return; // Rechazar cambio
        }

        // Si el valor es el mismo, no hacer nada
        if (EqualityComparer<T>.Default.Equals(_value, newValue))
        {
            //Console.WriteLine($"[Observable] Value not changed (equals). Type: {typeof(T).Name}");
            return;
        }

        //Console.WriteLine($"[Observable] SetValue called. Type: {typeof(T).Name}, Subscribers: {_subscribers.Count}");

        // Callback pre-cambio
        _onBeforeChange?.Invoke(newValue);

        // Cambiar valor
        _value = newValue;

        // Notificar suscriptores tipados
        // CRITICAL: Iterate over a copy to allow subscribers to unsubscribe during notification
        // (e.g. Computed re-evaluating and disposing old subscriptions)
        var subscribersCopy = _subscribers.ToArray();
        //Console.WriteLine($"[Observable] Notifying {subscribersCopy.Length} typed subscribers");
        foreach (var subscriber in subscribersCopy)
        {
            try
            {
                subscriber(newValue);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Observable] ERROR in subscriber: {ex.Message}");
            }
        }

        // Notificar suscriptores simples
        foreach (var subscriber in _simpleSubscribers.ToArray())
        {
            try
            {
                subscriber();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Observable] ERROR in simple subscriber: {ex.Message}");
            }
        }

        // Callback post-cambio
        _onAfterChange?.Invoke(newValue);

        // Invalidar UI (si se configuró)
        _onChangeUI?.Invoke();
    }

    public IDisposable Subscribe(Action<T> callback)
    {
        _subscribers.Add(callback);
        //Console.WriteLine($"[Observable] Subscribed (typed). Type: {typeof(T).Name}, Total subscribers: {_subscribers.Count}");
        return new Unsubscriber(() =>
        {
            _subscribers.Remove(callback);
            //Console.WriteLine($"[Observable] Unsubscribed (typed). Type: {typeof(T).Name}, Remaining subscribers: {_subscribers.Count}");
        });
    }

    public IDisposable Subscribe(Action callback)
    {
        _simpleSubscribers.Add(callback);
        //Console.WriteLine($"[Observable] Subscribed (simple). Type: {typeof(T).Name}, Total subscribers: {_simpleSubscribers.Count}");
        return new Unsubscriber(() =>
        {
            _simpleSubscribers.Remove(callback);
            //Console.WriteLine($"[Observable] Unsubscribed (simple). Type: {typeof(T).Name}, Remaining subscribers: {_simpleSubscribers.Count}");
        });
    }

    /// <summary>
    /// Crea una propiedad computed que depende de este Observable
    /// </summary>
    public Computed<TResult> Map<TResult>(Func<T, TResult> selector)
    {
        return new Computed<TResult>(() => selector(Value));
    }

    /// <summary>
    /// Suscriptor que se ejecuta con un lado effect (side effect)
    /// </summary>
    public IDisposable Watch(Action<T> effect)
    {
        // Ejecutar inmediatamente
        effect(Value);

        // Suscribirse a cambios futuros
        return Subscribe(effect);
    }

    /// <summary>
    /// Reset al valor inicial
    /// </summary>
    public void Reset(T initialValue)
    {
        Value = initialValue;
    }

    private class Unsubscriber : IDisposable
    {
        private readonly Action _unsubscribe;

        public Unsubscriber(Action unsubscribe)
        {
            _unsubscribe = unsubscribe;
        }

        public void Dispose()
        {
            _unsubscribe();
        }
    }
}
