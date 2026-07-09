using System.Drawing.Drawing2D;

using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Drawing;

public static class Glyphs
{
    public static void DrawWaveform(Graphics g, Rectangle bounds, Color color)
    {
        using var brush = new SolidBrush(color);

        float unit = bounds.Width / 16f;
        float barWidth = unit * 2.4f;

        DrawBar(g, brush, bounds, unit, barWidth, x: 1, yTop: 6, height: 4);
        DrawBar(g, brush, bounds, unit, barWidth, x: 5, yTop: 3, height: 10);
        DrawBar(g, brush, bounds, unit, barWidth, x: 9, yTop: 1, height: 14);
        DrawBar(g, brush, bounds, unit, barWidth, x: 13, yTop: 5, height: 6);
    }

    private static void DrawBar(Graphics g, Brush brush, Rectangle bounds, float unit, float barWidth, float x, float yTop, float height)
    {
        var rect = new RectangleF(bounds.X + x * unit, bounds.Y + yTop * unit, barWidth, height * unit);
        float radius = Math.Min(barWidth / 2f, 1.4f * unit);

        using GraphicsPath path = Theme.RoundedRect(Rectangle.Round(rect), (int)radius);
        g.FillPath(brush, path);
    }

    public static void DrawSpeaker(Graphics g, Rectangle bounds, Color color, bool muted = false)
    {
        var prevMode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var brush = new SolidBrush(color);

        float unit = bounds.Width / 24f;
        float ox = bounds.X;
        float oy = bounds.Y;

        PointF[] cone =
        [
            new PointF(ox + 4 * unit, oy + 9 * unit),
            new PointF(ox + 4 * unit, oy + 15 * unit),
            new PointF(ox + 8 * unit, oy + 15 * unit),
            new PointF(ox + 13 * unit, oy + 20 * unit),
            new PointF(ox + 13 * unit, oy + 4 * unit),
            new PointF(ox + 8 * unit, oy + 9 * unit)
        ];

        g.FillPolygon(brush, cone);

        if (muted)
        {
            using var pen = new Pen(color, Math.Max(1.4f, unit * 1.1f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(pen, ox + 2.5f * unit, oy + 3f * unit, ox + 21.5f * unit, oy + 21f * unit);
        }

        g.SmoothingMode = prevMode;
    }

    public static void DrawPlus(Graphics g, Rectangle bounds, Color color, float strokeWidth = 1.4f)
    {
        var prevMode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var pen = new Pen(color, strokeWidth) { StartCap = LineCap.Round, EndCap = LineCap.Round };

        float midX = bounds.X + bounds.Width / 2f;
        float midY = bounds.Y + bounds.Height / 2f;

        g.DrawLine(pen, midX, bounds.Top, midX, bounds.Bottom);
        g.DrawLine(pen, bounds.Left, midY, bounds.Right, midY);

        g.SmoothingMode = prevMode;
    }

    public static void DrawChevron(Graphics g, Rectangle bounds, Color color, bool pointingUp = false)
    {
        var prevMode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var pen = new Pen(color, 1.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

        float left = bounds.Left;
        float right = bounds.Right;
        float mid = bounds.Left + bounds.Width / 2f;
        float top = pointingUp ? bounds.Bottom : bounds.Top;
        float bottom = pointingUp ? bounds.Top : bounds.Bottom;

        g.DrawLines(pen, [new PointF(left, top), new PointF(mid, bottom), new PointF(right, top)]);

        g.SmoothingMode = prevMode;
    }

    public static void DrawMinimizeGlyph(Graphics g, Rectangle bounds, Color color)
    {
        float y = bounds.Top + bounds.Height / 2f;
        float half = bounds.Width / 2f;

        using var pen = new Pen(color, 1f);
        g.DrawLine(pen, bounds.Left + bounds.Width / 2f - half, y, bounds.Left + bounds.Width / 2f + half, y);
    }

    public static void DrawMaximizeGlyph(Graphics g, Rectangle bounds, Color color)
    {
        using var pen = new Pen(color, 1f);
        g.DrawRectangle(pen, bounds);
    }

    public static void DrawRestoreGlyph(Graphics g, Rectangle bounds, Color color)
    {
        using var pen = new Pen(color, 1f);

        int offset = Math.Max(2, bounds.Width / 4);
        var back = new Rectangle(bounds.X + offset, bounds.Y, bounds.Width - offset, bounds.Height - offset);
        var front = new Rectangle(bounds.X, bounds.Y + offset, bounds.Width - offset, bounds.Height - offset);

        g.DrawRectangle(pen, back);
        g.FillRectangle(new SolidBrush(Theme.WindowBackground), front);
        g.DrawRectangle(pen, front);
    }

    public static void DrawCloseGlyph(Graphics g, Rectangle bounds, Color color)
    {
        var prevMode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var pen = new Pen(color, 1.1f) { StartCap = LineCap.Round, EndCap = LineCap.Round };

        g.DrawLine(pen, bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
        g.DrawLine(pen, bounds.Right, bounds.Top, bounds.Left, bounds.Bottom);

        g.SmoothingMode = prevMode;
    }
}
