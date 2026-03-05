using RUI.Core;
using SkiaSharp;

namespace RUI.Layout;

public class Panel : VisualElement
{
    public IList<VisualElement> Children { get; } = new List<VisualElement>();

    public Panel Add(VisualElement child)
    {
        ArgumentNullException.ThrowIfNull(child);
        EnsureGeneratedTrackingInitialized();
        child.EnsureGeneratedTrackingInitialized();
        child.Parent = this;
        Children.Add(child);
        MarkNeedsLayout();
        return this;
    }

    public override void Measure(in Size availableSize)
    {
        base.Measure(availableSize);
        foreach (var child in Children)
            child.Measure(availableSize);
    }

    public override void Draw(SKCanvas canvas)
    {
        base.Draw(canvas);
        foreach (var child in Children)
            child.Draw(canvas);
    }

    public override bool HandlePointerDown(float x, float y)
    {
        for (var i = Children.Count - 1; i >= 0; i--)
        {
            if (Children[i].HandlePointerDown(x, y))
                return true;
        }

        return base.HandlePointerDown(x, y);
    }

    internal override void ResetDirtyFlags()
    {
        base.ResetDirtyFlags();
        foreach (var child in Children)
            child.ResetDirtyFlags();
    }
}
