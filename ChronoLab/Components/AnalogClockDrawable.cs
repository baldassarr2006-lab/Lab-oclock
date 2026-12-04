using Microsoft.Maui.Graphics;

namespace ChronoLab.Components;

/// <summary>
/// Draws the clock face, minute marks, hour marks, and hands using vector primitives.
/// </summary>
public sealed class AnalogClockDrawable : IDrawable
{
    private static readonly Color FaceColor = Color.FromArgb("#FFFFFF");
    private static readonly Color FaceBorderColor = Color.FromArgb("#777777");
    private static readonly Color MarkColor = Color.FromArgb("#888888");
    private static readonly Color HourHandColor = Color.FromArgb("#333333");
    private static readonly Color MinuteHandColor = Color.FromArgb("#315F86");
    private static readonly Color SecondHandColor = Color.FromArgb("#C3423F");
    private static readonly Color CenterColor = Color.FromArgb("#333333");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float side = Math.Min(dirtyRect.Width, dirtyRect.Height);
        if (side <= 0)
        {
            return;
        }

        float radius = side * 0.46f;
        float centerX = dirtyRect.X + dirtyRect.Width / 2f;
        float centerY = dirtyRect.Y + dirtyRect.Height / 2f;

        // Clock face.
        canvas.FillColor = FaceColor;
        canvas.FillEllipse(centerX - radius, centerY - radius, radius * 2f, radius * 2f);
        canvas.StrokeColor = FaceBorderColor;
        canvas.StrokeSize = 3f;
        canvas.DrawEllipse(centerX - radius, centerY - radius, radius * 2f, radius * 2f);

        // Sixty minute marks; every fifth mark is longer and thicker.
        for (int mark = 0; mark < 60; mark++)
        {
            double angle = mark * Math.PI / 30d - Math.PI / 2d;
            bool isHourMark = mark % 5 == 0;
            float innerRadius = radius * (isHourMark ? 0.78f : 0.85f);
            float outerRadius = radius * 0.91f;

            float x1 = centerX + (float)Math.Cos(angle) * innerRadius;
            float y1 = centerY + (float)Math.Sin(angle) * innerRadius;
            float x2 = centerX + (float)Math.Cos(angle) * outerRadius;
            float y2 = centerY + (float)Math.Sin(angle) * outerRadius;

            canvas.StrokeColor = isHourMark ? CenterColor : MarkColor;
            canvas.StrokeSize = isHourMark ? 3f : 1.25f;
            canvas.DrawLine(x1, y1, x2, y2);
        }

        DateTime now = DateTime.Now;

        double hourAngle = ((now.Hour % 12) + now.Minute / 60d + now.Second / 3600d) * Math.PI / 6d;
        double minuteAngle = (now.Minute + now.Second / 60d) * Math.PI / 30d;
        double secondAngle = now.Second * Math.PI / 30d;

        DrawHand(canvas, centerX, centerY, radius * 0.52f, hourAngle, 5f, HourHandColor);
        DrawHand(canvas, centerX, centerY, radius * 0.72f, minuteAngle, 3.5f, MinuteHandColor);
        DrawHand(canvas, centerX, centerY, radius * 0.83f, secondAngle, 1.6f, SecondHandColor);

        // Center pin.
        canvas.FillColor = SecondHandColor;
        canvas.FillEllipse(centerX - 5f, centerY - 5f, 10f, 10f);
        canvas.FillColor = CenterColor;
        canvas.FillEllipse(centerX - 2f, centerY - 2f, 4f, 4f);
    }

    private static void DrawHand(
        ICanvas canvas,
        float centerX,
        float centerY,
        float length,
        double angle,
        float thickness,
        Color color)
    {
        double drawingAngle = angle - Math.PI / 2d;
        float endX = centerX + (float)Math.Cos(drawingAngle) * length;
        float endY = centerY + (float)Math.Sin(drawingAngle) * length;

        canvas.StrokeColor = color;
        canvas.StrokeSize = thickness;
        canvas.DrawLine(centerX, centerY, endX, endY);
    }
}
