using System.Runtime.CompilerServices;

namespace RUI.Reactivity;

internal static class GeneratedTrackExtensions
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        global::RUI.Reactivity.GeneratedTrackRegistry.Register<global::RUI.Controls.Button>(static e =>
        {
            e.TrackGeneratedLayout(e.Text);
            e.TrackGeneratedLayout(e.FontSize);
            e.TrackGeneratedPaint(e.Foreground);
        });
        global::RUI.Reactivity.GeneratedTrackRegistry.Register<global::RUI.Controls.StackPanel>(static e =>
        {
            e.TrackGeneratedLayout(e.Orientation);
            e.TrackGeneratedLayout(e.Spacing);
        });
        global::RUI.Reactivity.GeneratedTrackRegistry.Register<global::RUI.Controls.TextBlock>(static e =>
        {
            e.TrackGeneratedLayout(e.Text);
            e.TrackGeneratedLayout(e.FontSize);
            e.TrackGeneratedPaint(e.Foreground);
        });
    }
}