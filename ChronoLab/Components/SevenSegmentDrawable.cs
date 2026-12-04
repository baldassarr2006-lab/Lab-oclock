using Microsoft.Maui.Graphics;

namespace ChronoLab.Components;

/// <summary>
/// Paints HH:MM:SS.hh as seven-segment digits built from rectangles and ellipses.
/// </summary>
public sealed class SevenSegmentDrawable : IDrawable
{
    // Segment names: a=top, b=upper-right, c=lower-right, d=bottom,
    // e=lower-left, f=upper-left, g=middle.
    private static readonly string[] DigitPatterns =
    {
        "abcdef",   // 0
        "bc",       // 1
        "abged",    // 2
        "abgcd",    // 3
        "fgbc",     // 4
        "afgcd",    // 5
        "afgecd",   // 6
        "abc",      // 7
        "abcdefg",  // 8
        "abfgcd"    // 9
    };

    private static readonly Color ActiveColor = Color.FromArgb("#315F86");
    private static readonly Color InactiveColor = Color.FromArgb("#E0E0E0");

    public TimeSpan Elapsed { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (dirtyRect.Width <= 0 || dirtyRect.Height <= 0)
        {
            return;
        }

        int hours = Math.Min(99, (int)Elapsed.TotalHours);
        int minutes = Elapsed.Minutes;
        int seconds = Elapsed.Seconds;
        int hundredths = Elapsed.Milliseconds / 10;
        string value = $"{hours:00}:{minutes:00}:{seconds:00}.{hundredths:00}";

        const int characterCount = 11;
        float cellWidth = Math.Min(25f, (dirtyRect.Width - 24f) / 11.5f);
        float gap = cellWidth * 0.12f;
        float step = cellWidth + gap;
        float totalWidth = characterCount * cellWidth + (characterCount - 1) * gap;
        float startX = dirtyRect.X + (dirtyRect.Width - totalWidth) / 2f;
        float digitHeight = Math.Min(62f, dirtyRect.Height * 0.68f);
        float digitWidth = cellWidth * 0.82f;
        float digitY = dirtyRect.Y + (dirtyRect.Height - digitHeight) / 2f;
        float segmentThickness = Math.Max(2.2f, Math.Min(digitWidth, digitHeight) * 0.105f);

        for (int index = 0; index < value.Length; index++)
        {
            char character = value[index];
            float cellX = startX + index * step;

            if (char.IsDigit(character))
            {
                float digitX = cellX + (cellWidth - digitWidth) / 2f;
                DrawDigit(canvas, character - '0', digitX, digitY,
                    digitWidth, digitHeight, segmentThickness);
            }
            else if (character == ':')
            {
                float diameter = segmentThickness * 1.05f;
                float dotX = cellX + (cellWidth - diameter) / 2f;
                canvas.FillColor = ActiveColor;
                canvas.FillEllipse(dotX, digitY + digitHeight * 0.31f, diameter, diameter);
                canvas.FillEllipse(dotX, digitY + digitHeight * 0.68f, diameter, diameter);
            }
            else if (character == '.')
            {
                float diameter = segmentThickness * 1.2f;
                float dotX = cellX + (cellWidth - diameter) / 2f;
                canvas.FillColor = ActiveColor;
                canvas.FillEllipse(dotX, digitY + digitHeight - diameter, diameter, diameter);
            }
        }
    }

    private static void DrawDigit(
        ICanvas canvas,
        int digit,
        float x,
        float y,
        float width,
        float height,
        float thickness)
    {
        string activeSegments = DigitPatterns[digit];
        float middleY = y + height / 2f - thickness / 2f;
        float lowerHalfHeight = height / 2f - thickness;

        DrawSegment(canvas, activeSegments, 'a', x + thickness, y,
            width - thickness * 2f, thickness);
        DrawSegment(canvas, activeSegments, 'b', x + width - thickness, y + thickness,
            thickness, lowerHalfHeight);
        DrawSegment(canvas, activeSegments, 'c', x + width - thickness, middleY + thickness,
            thickness, lowerHalfHeight);
        DrawSegment(canvas, activeSegments, 'd', x + thickness, y + height - thickness,
            width - thickness * 2f, thickness);
        DrawSegment(canvas, activeSegments, 'e', x, middleY + thickness,
            thickness, lowerHalfHeight);
        DrawSegment(canvas, activeSegments, 'f', x, y + thickness,
            thickness, lowerHalfHeight);
        DrawSegment(canvas, activeSegments, 'g', x + thickness, middleY,
            width - thickness * 2f, thickness);
    }

    private static void DrawSegment(
        ICanvas canvas,
        string activeSegments,
        char segment,
        float x,
        float y,
        float width,
        float height)
    {
        canvas.FillColor = activeSegments.Contains(segment) ? ActiveColor : InactiveColor;
        canvas.FillRectangle(x, y, Math.Max(0, width), Math.Max(0, height));
    }
}
