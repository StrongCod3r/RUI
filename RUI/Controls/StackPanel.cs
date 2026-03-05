using RUI.Layout;
using RUI.Reactivity;
using SkiaSharp;

namespace RUI.Controls;

public enum Orientation
{
    Vertical,
    Horizontal
}

public class StackPanel : Panel
{
    public ReactiveProperty<Orientation> Orientation { get; } = new(Controls.Orientation.Vertical);
    public ReactiveProperty<float> Spacing { get; } = new(8f);

    public StackPanel()
    {
        Track(Orientation);
        Track(Spacing);
    }

    public override void Measure(in Size availableSize)
    {
        base.Measure(availableSize);

        var x = Bounds.Left + Padding.Value.Left;
        var y = Bounds.Top + Padding.Value.Top;
        var maxWidth = 0f;
        var maxHeight = 0f;

        foreach (var child in Children)
        {
            child.Measure(availableSize);
            var childRect = child.Bounds;

            if (Orientation.Value == Controls.Orientation.Vertical)
            {
                var arranged = SKRect.Create(x + child.Margin.Value.Left, y + child.Margin.Value.Top, childRect.Width, childRect.Height);
                child.Arrange(arranged);
                y += childRect.Height + child.Margin.Value.Vertical + Spacing.Value;
                maxWidth = Math.Max(maxWidth, childRect.Width + child.Margin.Value.Horizontal);
                maxHeight = y - Bounds.Top;
            }
            else
            {
                var arranged = SKRect.Create(x + child.Margin.Value.Left, y + child.Margin.Value.Top, childRect.Width, childRect.Height);
                child.Arrange(arranged);
                x += childRect.Width + child.Margin.Value.Horizontal + Spacing.Value;
                maxHeight = Math.Max(maxHeight, childRect.Height + child.Margin.Value.Vertical);
                maxWidth = x - Bounds.Left;
            }
        }

        if (Width.Value is null || Height.Value is null)
        {
            var width = Width.Value ?? Math.Max(0, maxWidth + Padding.Value.Horizontal);
            var height = Height.Value ?? Math.Max(0, maxHeight + Padding.Value.Vertical);
            Arrange(SKRect.Create(Bounds.Left, Bounds.Top, width, height));
        }
    }
}
