using RUI;
using RUI.Controls;
using RUI.Core;
using RUI.Reactivity;
using SkiaSharp;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace RUI.Sample;

internal static class SampleUiFactory
{
    public static UIRoot Create()
    {
        var counter = new BehaviorSubject<int>(0);
        var now = Observable.Interval(TimeSpan.FromSeconds(1))
                    .StartWith(0)
                    .Select(_ => DateTime.Now.ToString("HH:mm:ss"));

        var root = new StackPanel()
            .Padding(new Thickness(32))
            .Children(
                new StackPanel()
                    .Background(SKColor.Parse("#111827"))
                    .Padding(new Thickness(24))
                    .Radius(14)
                    .Size(420, 220)
                    .Children(
                        // Text
                        new TextBlock()
                            .Font(28, SKColors.White)
                            .BindText(counter.Select(c => $"Contador reactivo: {c}")),
                        // Counter
                        new TextBlock()
                            .Font(16, SKColor.Parse("#93C5FD"))
                            .BindText(now.Select(t => $"Hora: {t}")),
                        // Increment
                        new Button()
                            .Text("Incrementar")
                            .OnClick(() => counter.OnNext(counter.Value + 1))
                            .Size(220, 50)
                     )
            );

        return new UIRoot(root);
    }
}
