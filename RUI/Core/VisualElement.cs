using RUI.Layout;
using RUI.Reactivity;
using SkiaSharp;
using System.Reactive;
using System.Reactive.Subjects;

namespace RUI.Core;

public abstract class VisualElement : IDisposable
{
    private readonly CompositeDisposable _subscriptions = new();
    private readonly Subject<Unit> _invalidated = new();

    public ReactiveProperty<bool> IsVisible { get; } = new(true);
    public ReactiveProperty<bool> IsEnabled { get; } = new(true);
    public ReactiveProperty<float?> Width { get; } = new(null);
    public ReactiveProperty<float?> Height { get; } = new(null);
    public ReactiveProperty<Thickness> Margin { get; } = new(new Thickness(0));
    public ReactiveProperty<Thickness> Padding { get; } = new(new Thickness(0));
    public ReactiveProperty<SKColor> Background { get; } = new(SKColors.Transparent);
    public ReactiveProperty<CornerRadius> CornerRadius { get; } = new(new CornerRadius(0));

    public SKRect Bounds { get; private set; }
    public IObservable<Unit> WhenInvalidated => _invalidated;
    public Panel? Parent { get; internal set; }

    protected VisualElement()
    {
        Track(IsVisible);
        Track(IsEnabled);
        Track(Width);
        Track(Height);
        Track(Margin);
        Track(Padding);
        Track(Background);
        Track(CornerRadius);
    }

    public virtual void Measure(in Size availableSize)
    {
        var width = Width.Value ?? availableSize.Width;
        var height = Height.Value ?? availableSize.Height;
        Bounds = SKRect.Create(0, 0, Math.Max(0, width), Math.Max(0, height));
    }

    public virtual void Arrange(in SKRect bounds)
    {
        Bounds = bounds;
    }

    public virtual void Draw(SKCanvas canvas)
    {
        if (!IsVisible.Value)
            return;

        if (Background.Value != SKColors.Transparent)
        {
            using var paint = new SKPaint
            {
                Color = Background.Value,
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };

            var radius = CornerRadius.Value.TopLeft;
            if (radius > 0)
                canvas.DrawRoundRect(Bounds, radius, radius, paint);
            else
                canvas.DrawRect(Bounds, paint);
        }
    }

    public virtual bool HandlePointerDown(float x, float y) => false;

    public void RegisterDisposable(IDisposable disposable) => _subscriptions.Add(disposable);

    protected void Invalidate()
    {
        _invalidated.OnNext(Unit.Default);
        Parent?.NotifyChildInvalidated();
    }

    internal void NotifyChildInvalidated() => Invalidate();

    protected void Track<T>(ReactiveProperty<T> property)
    {
        RegisterDisposable(property.Changed.Subscribe(_ => Invalidate()));
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
        _invalidated.Dispose();
    }
}

public sealed class CompositeDisposable : IDisposable
{
    private readonly List<IDisposable> _items = new();

    public void Add(IDisposable disposable)
    {
        if (disposable is null)
            return;

        _items.Add(disposable);
    }

    public void Dispose()
    {
        foreach (var item in _items)
            item.Dispose();

        _items.Clear();
    }
}
