using RUI.Sample;
using Silk.NET.Maths;

using var ui = SampleUiFactory.Create();
using var windowHost = new SkiaWindowHost(
    ui,
    "RUI.Sample - Silk.NET + SkiaSharp",
    new Vector2D<int>(1024, 640));

windowHost.Run();
