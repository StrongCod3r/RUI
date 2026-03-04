using System;
using System.Collections.Generic;

namespace RUI.Reactivity;

/// <summary>
/// Propiedad derivada que se recalcula automáticamente cuando sus dependencias cambian.
/// Implementa lazy evaluation: solo calcula si se accede.
/// </summary>
public class Computed<T> : IReactive<T>
{
    private readonly Func<T> _compute;
    private T? _cachedValue;
    private bool _isDirty = true;
    private readonly List<Action<T>> _subscribers = new();
    private readonly List<Action> _simpleSubscribers = new();
    private readonly HashSet<IReactive> _dependencies = new();
    private readonly List<IDisposable> _subscriptions = new();

    public T Value
    {
        get
        {
            ReactionContext.TrackDependency(this);

            if (_isDirty)
            {
                RecompileValue();
            }

            return _cachedValue!;
        }
    }

    public Computed(Func<T> compute)
    {
        _compute = compute ?? throw new ArgumentNullException(nameof(compute));
        TrackDependencies();
    }

    private void TrackDependencies()
    {
        _dependencies.Clear();

        // Ejecutar el compute dentro del contexto de tracking
        ReactionContext.EnterTracking(_dependencies);
        try
        {
            _cachedValue = _compute();
            _isDirty = false;
        }
        finally
        {
            ReactionContext.ExitTracking();
        }

        // Suscribirse a cambios de las dependencias
        foreach (var dep in _dependencies)
        {
            var subscription = dep.Subscribe(OnDependencyChanged);
            _subscriptions.Add(subscription);
        }
    }

    private void OnDependencyChanged()
    {
        if (!_isDirty)
        {
            _isDirty = true;

            // Notificar a suscriptores que el valor cambió
            var newValue = Value; // Esto recalcula si está dirty
            NotifySubscribers(newValue);
        }
    }

    private void RecompileValue()
    {
        // Limpiar suscripciones anteriores
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }
        _subscriptions.Clear();

        // Re-ejecutar tracking y compute
        _dependencies.Clear();
        ReactionContext.EnterTracking(_dependencies);
        try
        {
            _cachedValue = _compute();
            _isDirty = false;
        }
        finally
        {
            ReactionContext.ExitTracking();
        }

        // Suscribirse a nuevas dependencias
        foreach (var dep in _dependencies)
        {
            var subscription = dep.Subscribe(OnDependencyChanged);
            _subscriptions.Add(subscription);
        }
    }

    private void NotifySubscribers(T newValue)
    {
        // CRITICAL: Iterate over a copy to allow subscribers to unsubscribe during notification
        foreach (var subscriber in _subscribers.ToArray())
        {
            subscriber(newValue);
        }

        foreach (var subscriber in _simpleSubscribers.ToArray())
        {
            subscriber();
        }
    }

    public IDisposable Subscribe(Action<T> callback)
    {
        _subscribers.Add(callback);
        return new Unsubscriber(() => _subscribers.Remove(callback));
    }

    public IDisposable Subscribe(Action callback)
    {
        _simpleSubscribers.Add(callback);
        return new Unsubscriber(() => _simpleSubscribers.Remove(callback));
    }

    /// <summary>
    /// Crea una nueva Computed que depende de esta
    /// </summary>
    public Computed<TResult> Map<TResult>(Func<T, TResult> selector)
    {
        return new Computed<TResult>(() => selector(Value));
    }

    /// <summary>
    /// Ejecutar un side effect cuando el valor cambia
    /// </summary>
    public IDisposable Watch(Action<T> effect)
    {
        // Ejecutar inmediatamente
        effect(Value);

        // Suscribirse a cambios futuros
        return Subscribe(effect);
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
