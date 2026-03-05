using RUI.Core;
using SkiaSharp;

namespace RUI.Rendering;

public sealed class SkiaRenderer
{
    public void Render(VisualElement root, SKCanvas canvas, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(canvas);

        canvas.Clear(SKColor.Parse("#0B1020"));
        root.Measure(new Size(width, height));
        root.Arrange(SKRect.Create(0, 0, width, height));
        root.Draw(canvas);
    }
}
