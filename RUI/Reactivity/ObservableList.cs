namespace RUI.Reactivity;

/// <summary>
/// Lista reactiva que notifica cuando se agregan/remueven/cambian items
/// Perfecto para ListView, repetidores, etc.
/// </summary>
public class ObservableList<T> : IReactive, IList<T>
{
    private readonly List<T> _items = new();
    private readonly List<Action<ObservableListChange<T>>> _changeSubscribers = new();
    private readonly List<Action> _simpleSubscribers = new();
    private Action? _onChangeUI;

    public int Count
    {
        get
        {
            ReactionContext.TrackDependency(this);
            return _items.Count;
        }
    }

    public bool IsReadOnly => false;

    public T this[int index]
    {
        get => _items[index];
        set => SetItem(index, value);
    }

    public ObservableList()
    {
    }

    public ObservableList(IEnumerable<T> items)
    {
        _items.AddRange(items);
    }

    /// <summary>
    /// Establece la acción para invalidar UI
    /// </summary>
    public ObservableList<T> SetUIInvalidationAction(Action action)
    {
        _onChangeUI = action;
        return this;
    }

    public void Add(T item)
    {
        var index = _items.Count;
        _items.Add(item);
        NotifyChange(new ObservableListChange<T>(
            ChangeType.Added,
            index,
            item,
            default!
        ));
    }

    public void Insert(int index, T item)
    {
        _items.Insert(index, item);
        NotifyChange(new ObservableListChange<T>(
            ChangeType.Added,
            index,
            item,
            default!
        ));
    }

    public bool Remove(T item)
    {
        var index = _items.IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    public void RemoveAt(int index)
    {
        var item = _items[index];
        _items.RemoveAt(index);
        NotifyChange(new ObservableListChange<T>(
            ChangeType.Removed,
            index,
            default!,
            item
        ));
    }

    public void Clear()
    {
        if (_items.Count > 0)
        {
            _items.Clear();
            NotifyChange(new ObservableListChange<T>(
                ChangeType.Cleared,
                -1,
                default!,
                default!
            ));
        }
    }

    public bool Contains(T item) => _items.Contains(item);

    public int IndexOf(T item) => _items.IndexOf(item);

    public void CopyTo(T[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);

    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    private void SetItem(int index, T value)
    {
        var oldValue = _items[index];
        if (!EqualityComparer<T>.Default.Equals(oldValue, value))
        {
            _items[index] = value;
            NotifyChange(new ObservableListChange<T>(
                ChangeType.Modified,
                index,
                value,
                oldValue
            ));
        }
    }

    private void NotifyChange(ObservableListChange<T> change)
    {
        foreach (var subscriber in _changeSubscribers.ToArray())
        {
            subscriber(change);
        }

        foreach (var subscriber in _simpleSubscribers.ToArray())
        {
            subscriber();
        }

        _onChangeUI?.Invoke();
    }

    /// <summary>
    /// Suscribirse a cambios de la lista
    /// </summary>
    public IDisposable Subscribe(Action<ObservableListChange<T>> callback)
    {
        _changeSubscribers.Add(callback);
        return new Unsubscriber(() => _changeSubscribers.Remove(callback));
    }

    /// <summary>
    /// Suscribirse a cualquier cambio (sin detalles)
    /// </summary>
    public IDisposable Subscribe(Action callback)
    {
        _simpleSubscribers.Add(callback);
        return new Unsubscriber(() => _simpleSubscribers.Remove(callback));
    }

    /// <summary>
    /// Ejecutar un effect cuando la lista cambia
    /// </summary>
    public IDisposable Watch(Action<ObservableListChange<T>> effect)
    {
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

/// <summary>
/// Tipo de cambio en una lista observable
/// </summary>
public enum ChangeType
{
    Added,
    Removed,
    Modified,
    Cleared
}

/// <summary>
/// Información sobre un cambio en ObservableList
/// </summary>
public readonly struct ObservableListChange<T>
{
    public ChangeType Type { get; }
    public int Index { get; }
    public T NewValue { get; }
    public T OldValue { get; }

    public ObservableListChange(ChangeType type, int index, T newValue, T oldValue)
    {
        Type = type;
        Index = index;
        NewValue = newValue;
        OldValue = oldValue;
    }
}
