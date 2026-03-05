using RUI.Core;
using RUI.Reactivity;
using SkiaSharp;
using System.Reactive;
using System.Reactive.Subjects;

namespace RUI.Controls;

public class Button : VisualElement
{
    private readonly Subject<Unit> _clickSubject = new();

    public ReactiveProperty<string> Text { get; } = new("Button");
    public ReactiveProperty<float> FontSize { get; } = new(16f);
    public ReactiveProperty<SKColor> Foreground { get; } = new(SKColors.White);

    public IObservable<Unit> Clicked => _clickSubject;

    public Button()
    {
        Background.Value = SKColor.Parse("#2563EB");
        CornerRadius.Value = 10;
        Padding.Value = new Thickness(14, 10);

        TrackLayout(Text);
        TrackLayout(FontSize);
        TrackPaint(Foreground);
    }

    public override void Measure(in Size availableSize)
    {
        using var paint = new SKPaint { TextSize = FontSize.Value, IsAntialias = true };
        var textWidth = paint.MeasureText(Text.Value);
        var textHeight = paint.FontMetrics.Descent - paint.FontMetrics.Ascent;

        var width = Width.Value ?? (textWidth + Padding.Value.Horizontal + 20);
        var height = Height.Value ?? (textHeight + Padding.Value.Vertical + 12);

        Arrange(SKRect.Create(Bounds.Left, Bounds.Top, width, height));
    }

    public override void Draw(SKCanvas canvas)
    {
        base.Draw(canvas);

        using var textPaint = new SKPaint
        {
            Color = Foreground.Value,
            IsAntialias = true,
            TextSize = FontSize.Value
        };

        var metrics = textPaint.FontMetrics;
        var x = Bounds.MidX - textPaint.MeasureText(Text.Value) / 2f;
        var y = Bounds.MidY - (metrics.Ascent + metrics.Descent) / 2f;
        canvas.DrawText(Text.Value, x, y, textPaint);
    }

    public override bool HandlePointerDown(float x, float y)
    {
        if (!IsEnabled.Value || !IsVisible.Value)
            return false;

        if (!Bounds.Contains(x, y))
            return false;

        _clickSubject.OnNext(Unit.Default);
        return true;
    }
}
