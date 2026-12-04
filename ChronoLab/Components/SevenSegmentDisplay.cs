using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ChronoLab.Components;

/// <summary>
/// Reusable graphics-only display for stopwatch values.
/// No Label, TextBlock, TextBox, or ProgressBar is used for the time digits.
/// </summary>
public sealed class SevenSegmentDisplay : GraphicsView
{
    private readonly SevenSegmentDrawable _drawable = new();

    public SevenSegmentDisplay()
    {
        Drawable = _drawable;
        BackgroundColor = Colors.Transparent;
    }

    public TimeSpan Elapsed
    {
        get => _drawable.Elapsed;
        set
        {
            _drawable.Elapsed = value;
            Invalidate();
        }
    }
}
