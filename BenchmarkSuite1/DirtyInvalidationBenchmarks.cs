using BenchmarkDotNet.Attributes;
using RUI;
using RUI.Controls;
using RUI.Core;
using RUI.Layout;
using RUI.Reactivity;
using SkiaSharp;
using Microsoft.VSDiagnostics;

namespace RUI.Benchmarks;
[CPUUsageDiagnoser]
public class DirtyInvalidationBenchmarks
{
    private const int Width = 1024;
    private const int Height = 640;
    private UIRoot _ui = null!;
    private StackPanel _root = null!;
    private TextBlock _title = null!;
    private SKBitmap _bitmap = null!;
    private SKCanvas _canvas = null!;
    private bool _toggle;
    [GlobalSetup]
    public void Setup()
    {
        _title = new TextBlock().Font(28, SKColors.White).Text("Contador reactivo: 0");
        var clock = new TextBlock().Font(16, SKColor.Parse("#93C5FD")).Text("Hora: 00:00:00");
        var increment = new Button().Text("Incrementar").Size(220, 50);
        var card = new StackPanel().Background(SKColor.Parse("#111827")).Padding(new Thickness(24)).Radius(14).Children(_title, clock, increment).Size(420, 220);
        _root = new StackPanel().Padding(new Thickness(32)).Children(card).Size(Width, Height);
        _ui = new UIRoot(_root);
        _bitmap = new SKBitmap(Width, Height, SKColorType.Bgra8888, SKAlphaType.Premul);
        _canvas = new SKCanvas(_bitmap);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _canvas.Dispose();
        _bitmap.Dispose();
        _ui.Dispose();
    }

    [Benchmark(Baseline = true)]
    public void RenderAfterPaintChange()
    {
        _toggle = !_toggle;
        _title.Foreground.Value = _toggle ? SKColors.White : SKColor.Parse("#93C5FD");
        _ui.Render(_canvas, Width, Height);
    }

    [Benchmark]
    public void RenderAfterLayoutChange()
    {
        _toggle = !_toggle;
        _root.Padding.Value = _toggle ? new Thickness(32) : new Thickness(36);
        _ui.Render(_canvas, Width, Height);
    }
}