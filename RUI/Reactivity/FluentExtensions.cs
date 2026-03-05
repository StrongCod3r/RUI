using RUI.Core;
using RUI.Controls;
using SkiaSharp;
using System.Reactive.Linq;
using RUI.Layout;

namespace RUI.Reactivity;

public static class FluentExtensions
{
    public static T Size<T>(this T element, float width, float height) where T : VisualElement
    {
        element.Width.Value = width;
        element.Height.Value = height;
        return element;
    }

    public static T Background<T>(this T element, SKColor color) where T : VisualElement
    {
        element.Background.Value = color;
        return element;
    }

    public static T Margin<T>(this T element, Thickness margin) where T : VisualElement
    {
        element.Margin.Value = margin;
        return element;
    }

    public static T Padding<T>(this T element, Thickness padding) where T : VisualElement
    {
        element.Padding.Value = padding;
        return element;
    }

    public static T Radius<T>(this T element, float radius) where T : VisualElement
    {
        element.CornerRadius.Value = radius;
        return element;
    }

    public static T Bind<T, TValue>(this T element, IObservable<TValue> observable, Action<T, TValue> set) where T : VisualElement
    {
        var subscription = observable.Subscribe(value => set(element, value));
        element.RegisterDisposable(subscription);
        return element;
    }

    public static T Children<T>(this T panel, params VisualElement[] children) where T : Panel
    {
        foreach (var child in children)
            panel.Add(child);

        return panel;
    }

    public static TextBlock Text(this TextBlock text, string value)
    {
        text.Text.Value = value;
        return text;
    }

    public static TextBlock Font(this TextBlock text, float size, SKColor? color = null)
    {
        text.FontSize.Value = size;
        if (color.HasValue)
            text.Foreground.Value = color.Value;

        return text;
    }

    public static Button Text(this Button button, string value)
    {
        button.Text.Value = value;
        return button;
    }

    public static Button OnClick(this Button button, Action handler)
    {
        button.RegisterDisposable(button.Clicked.Subscribe(_ => handler()));
        return button;
    }

    public static Button BindText(this Button button, IObservable<string> stream)
    {
        return button.Bind(stream.DistinctUntilChanged(), static (b, value) => b.Text.Value = value);
    }

    public static TextBlock BindText(this TextBlock text, IObservable<string> stream)
    {
        return text.Bind(stream.DistinctUntilChanged(), static (t, value) => t.Text.Value = value);
    }
}
