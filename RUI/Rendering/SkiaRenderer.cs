using RUI.Core;
using SkiaSharp;

namespace RUI.Rendering;

public sealed class SkiaRenderer
{
    private static readonly SKColor ClearColor = SKColor.Parse("#0B1020");

    public void Render(VisualElement root, SKCanvas canvas, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(canvas);

        if (!root.NeedsLayout && !root.NeedsPaint)
            return;

        if (root.NeedsLayout)
        {
            root.Measure(new Size(width, height));
            root.Arrange(SKRect.Create(0, 0, width, height));
        }

        if (root.NeedsPaint)
        {
            canvas.Clear(ClearColor);
            root.Draw(canvas);
        }

        root.ResetDirtyFlags();
    }
}
