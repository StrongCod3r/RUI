using RUI;
using RUI.Core;
using RUI.Reactivity;
using SkiaSharp;

namespace RUI.Controls;

public class TextBlock : VisualElement
{
    public ReactiveProperty<string> Text { get; } = new(string.Empty);
    public ReactiveProperty<float> FontSize { get; } = new(16f);
    public ReactiveProperty<SKColor> Foreground { get; } = new(SKColors.White);

    public TextBlock()
    {
        TrackLayout(Text);
        TrackLayout(FontSize);
        TrackPaint(Foreground);
    }

    public override void Measure(in Size availableSize)
    {
        using var paint = new SKPaint { TextSize = FontSize.Value, IsAntialias = true };
        var width = Width.Value ?? paint.MeasureText(Text.Value);
        var metrics = paint.FontMetrics;
        var textHeight = metrics.Descent - metrics.Ascent;
        var height = Height.Value ?? textHeight;

        Arrange(SKRect.Create(Bounds.Left, Bounds.Top, width, height));
    }

    public override void Draw(SKCanvas canvas)
    {
        base.Draw(canvas);

        using var paint = new SKPaint
        {
            Color = Foreground.Value,
            TextSize = FontSize.Value,
            IsAntialias = true
        };

        var metrics = paint.FontMetrics;
        var x = Bounds.Left;
        var y = Bounds.Top - metrics.Ascent;
        canvas.DrawText(Text.Value, x, y, paint);
    }
}
