using RUI.Layout;
using RUI.Rendering;
using SkiaSharp;
using System.Reactive;
using System.Reactive.Subjects;

namespace RUI.Core;

public sealed class UIRoot : IDisposable
{
    private readonly Subject<Unit> _renderRequested = new();
    private readonly SkiaRenderer _renderer = new();
    private readonly CompositeDisposable _subscriptions = new();

    public Panel Root { get; }
    public IObservable<Unit> RenderRequested => _renderRequested;

    public UIRoot(Panel root)
    {
        Root = root;
        Root.EnsureGeneratedTrackingInitialized();
        _subscriptions.Add(root.WhenInvalidated.Subscribe(_ => _renderRequested.OnNext(Unit.Default)));
    }

    public void Render(SKCanvas canvas, int width, int height)
    {
        _renderer.Render(Root, canvas, width, height);
    }

    public bool PointerDown(float x, float y)
    {
        var handled = Root.HandlePointerDown(x, y);
        if (handled)
            _renderRequested.OnNext(Unit.Default);

        return handled;
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
        _renderRequested.Dispose();
    }
}
