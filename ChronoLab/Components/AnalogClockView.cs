using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ChronoLab.Components;

/// <summary>
/// Reusable analog clock component. It owns its drawing surface and refresh timer.
/// </summary>
public sealed class AnalogClockView : GraphicsView
{
    public AnalogClockView()
    {
        Drawable = new AnalogClockDrawable();
        BackgroundColor = Colors.Transparent;

        // Refresh once per second; the actual time is read from the system clock while drawing.
        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            Invalidate();
            return true;
        });
    }
}
