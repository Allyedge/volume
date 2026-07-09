using System.ComponentModel;
using System.Drawing.Drawing2D;

using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Controls;

public sealed class LevelBar : Control
{
    private const int Maximum = 1000;
    private const int BarHeight = 6;

    private double _displayValue;
    private int _targetValue;
    private bool _empty;

    public LevelBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);

        BackColor = Color.Transparent;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Empty
    {
        get => _empty;
        set { _empty = value; Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Value
    {
        get => _targetValue;
        set
        {
            value = Math.Clamp(value, 0, Maximum);

            if (value == _targetValue)
            {
                return;
            }

            _targetValue = value;
            _displayValue = value;
            Invalidate();
        }
    }

    public void SetValueInstant(int value)
    {
        Value = value;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var trackRect = new Rectangle(0, (Height - BarHeight) / 2, Width, BarHeight);

        using (var trackBrush = new SolidBrush(_empty ? Theme.LevelTrackEmpty : Theme.LevelTrack))
        using (GraphicsPath trackPath = Theme.RoundedRect(trackRect, BarHeight / 2))
        {
            g.FillPath(trackBrush, trackPath);
        }

        if (_empty)
        {
            return;
        }

        double fraction = _displayValue / Maximum;
        int fillWidth = (int)Math.Round(Width * fraction);

        if (fillWidth <= 0)
        {
            return;
        }

        int radius = Math.Min(BarHeight / 2, Math.Max(1, fillWidth / 2));
        var fillRect = new Rectangle(0, trackRect.Y, fillWidth, BarHeight);

        using var fillBrush = new SolidBrush(Theme.Accent);
        using GraphicsPath fillPath = Theme.RoundedRect(fillRect, radius);
        g.FillPath(fillBrush, fillPath);
    }
}
