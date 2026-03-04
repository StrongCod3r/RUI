using RUI.Reactivity;
using System.Reactive;
using System.Reactive.Subjects;

namespace RUI.Core;

public class VisualElement
{
    public ReactiveProperty<bool> IsEnabled { get; } = new(true);
    public ReactiveProperty<bool> IsVisible { get; } = new(true);

    protected readonly Subject<Unit> _invalidated = new();
    public IObservable<Unit> WhenInvalidated => _invalidated;


    protected void Invalidate()
    {
        _invalidated.OnNext(Unit.Default);
    }
}
