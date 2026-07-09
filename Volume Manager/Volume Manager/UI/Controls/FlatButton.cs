using System.ComponentModel;
using System.Drawing.Drawing2D;

using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Controls;

public enum FlatButtonKind
{
    Ghost,
    Primary,
    AccentGhost,
    WindowIcon,
    WindowClose
}

public sealed class FlatButton : Control
{
    public delegate void GlyphPainter(Graphics g, Rectangle bounds, Color color);

    private bool _hovered;
    private bool _pressed;
    private bool _toggled;
    private FlatButtonKind _kind = FlatButtonKind.Ghost;
    private int _cornerRadius = Theme.ButtonRadius;
    private GlyphPainter? _glyph;
    private int _glyphSize = 14;
    private int _glyphGap = 6;
    private bool _glyphAfterText;

    public FlatButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);

        BackColor = Color.Transparent;
        ForeColor = Theme.TextSecondary;
        Cursor = Cursors.Hand;
        Font = AppFonts.HeadingMediumWeight(12.5f);
        TabStop = false;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public FlatButtonKind Kind
    {
        get => _kind;
        set { _kind = value; Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GlyphPainter? Glyph
    {
        get => _glyph;
        set { _glyph = value; Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int GlyphSize
    {
        get => _glyphSize;
        set { _glyphSize = value; Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Toggled
    {
        get => _toggled;
        set { _toggled = value; Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool GlyphAfterText
    {
        get => _glyphAfterText;
        set { _glyphAfterText = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        _pressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _pressed = true;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _pressed = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);

        (Color background, Color border, Color foreground) = ResolveColors();

        if (_kind is FlatButtonKind.WindowIcon or FlatButtonKind.WindowClose)
        {
            if (background != Color.Transparent)
            {
                using var fillBrush = new SolidBrush(background);
                g.FillRectangle(fillBrush, ClientRectangle);
            }
        }
        else
        {
            using GraphicsPath path = Theme.RoundedRect(bounds, _cornerRadius);

            if (background != Color.Transparent)
            {
                using var fillBrush = new SolidBrush(background);
                g.FillPath(fillBrush, path);
            }

            if (border != Color.Transparent)
            {
                using var borderPen = new Pen(border, 1f);
                g.DrawPath(borderPen, path);
            }
        }

        DrawContent(g, foreground);
    }

    private (Color background, Color border, Color foreground) ResolveColors()
    {
        switch (_kind)
        {
            case FlatButtonKind.Primary:
            {
                Color bg = _pressed ? Theme.AccentPressed : _hovered ? Theme.AccentHover : Theme.Accent;
                return (bg, bg, Theme.AccentText);
            }

            case FlatButtonKind.AccentGhost:
            {
                Color fg = Theme.Accent;
                Color bg = _hovered ? Color.FromArgb(20, Theme.Accent.R, Theme.Accent.G, Theme.Accent.B) : Color.Transparent;
                return (bg, Theme.BorderAccent, fg);
            }

            case FlatButtonKind.WindowClose:
            {
                Color bg = _hovered ? Theme.CloseHoverBackground : Color.Transparent;
                Color fg = _hovered ? Color.White : Theme.TextSecondary;
                return (bg, Color.Transparent, fg);
            }

            case FlatButtonKind.WindowIcon:
            {
                Color bg = _hovered ? Theme.HoverOverlay : Color.Transparent;
                return (bg, Color.Transparent, Theme.TextSecondary);
            }

            default:
            {
                Color fg = _toggled ? Theme.Accent : Theme.TextSecondary;
                Color border = _toggled ? Theme.BorderAccent : Theme.BorderGhost;
                Color bg = _hovered ? Theme.HoverOverlay : Color.Transparent;
                return (bg, border, fg);
            }
        }
    }

    private void DrawContent(Graphics g, Color foreground)
    {
        bool hasGlyph = _glyph is not null;
        bool hasText = !string.IsNullOrEmpty(Text);

        Size textSize = hasText ? TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding) : Size.Empty;

        int contentWidth = (hasGlyph ? _glyphSize : 0) + (hasGlyph && hasText ? _glyphGap : 0) + textSize.Width;
        int startX = (Width - contentWidth) / 2;
        int centerY = Height / 2;

        if (hasGlyph && !_glyphAfterText)
        {
            var glyphBounds = new Rectangle(startX, centerY - _glyphSize / 2, _glyphSize, _glyphSize);
            _glyph!(g, glyphBounds, foreground);
            startX += _glyphSize + (hasText ? _glyphGap : 0);
        }

        if (hasText)
        {
            var textBounds = new Rectangle(startX, 0, textSize.Width, Height);
            TextRenderer.DrawText(g, Text, Font, textBounds, foreground, TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
            startX += textSize.Width + (hasGlyph ? _glyphGap : 0);
        }

        if (hasGlyph && _glyphAfterText)
        {
            var glyphBounds = new Rectangle(startX, centerY - _glyphSize / 2, _glyphSize, _glyphSize);
            _glyph!(g, glyphBounds, foreground);
        }
    }
}
