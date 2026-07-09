using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

using VolumeManager.UI.Drawing;
using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Controls;

public sealed class TitleBar : Panel
{
    private const int ButtonWidth = 44;

    private readonly Form _owner;
    private readonly Label _titleLabel;
    private readonly FlatButton _minimizeButton;
    private readonly FlatButton _maximizeButton;
    private readonly FlatButton _closeButton;

    public TitleBar(Form owner)
    {
        _owner = owner;

        Height = 40;
        BackColor = Theme.WindowBackground;
        DoubleBuffered = true;

        _titleLabel = new Label
        {
            Text = "Volume Manager",
            AutoSize = true,
            BackColor = Color.Transparent,
            ForeColor = Theme.TextTitle,
            Font = AppFonts.HeadingSemibold(12.5f),
            Location = new Point(41, 0),
            Anchor = AnchorStyles.Left
        };

        _minimizeButton = new FlatButton
        {
            Kind = FlatButtonKind.WindowIcon,
            Glyph = (g, bounds, color) => Glyphs.DrawMinimizeGlyph(g, bounds, color),
            GlyphSize = 10,
            Width = ButtonWidth
        };

        _maximizeButton = new FlatButton
        {
            Kind = FlatButtonKind.WindowIcon,
            GlyphSize = 9,
            Width = ButtonWidth
        };
        _maximizeButton.Glyph = (g, bounds, color) => PaintMaximizeGlyph(g, bounds, color);

        _closeButton = new FlatButton
        {
            Kind = FlatButtonKind.WindowClose,
            Glyph = (g, bounds, color) => Glyphs.DrawCloseGlyph(g, bounds, color),
            GlyphSize = 10,
            Width = ButtonWidth
        };

        _minimizeButton.Click += (_, _) => _owner.WindowState = FormWindowState.Minimized;
        _maximizeButton.Click += (_, _) => ToggleMaximize();
        _closeButton.Click += (_, _) => _owner.Close();

        Controls.Add(_titleLabel);
        Controls.Add(_minimizeButton);
        Controls.Add(_maximizeButton);
        Controls.Add(_closeButton);

        _owner.Resize += (_, _) => _maximizeButton.Invalidate();

        MouseDown += OnBackgroundMouseDown;
        DoubleClick += (_, _) => ToggleMaximize();

        Layout += (_, _) => PositionButtons();
        PositionButtons();
    }

    private void PositionButtons()
    {
        _closeButton.Location = new Point(Width - ButtonWidth, 0);
        _closeButton.Height = Height;

        _maximizeButton.Location = new Point(Width - ButtonWidth * 2, 0);
        _maximizeButton.Height = Height;

        _minimizeButton.Location = new Point(Width - ButtonWidth * 3, 0);
        _minimizeButton.Height = Height;

        _titleLabel.Top = (Height - _titleLabel.Height) / 2;
    }

    private void ToggleMaximize()
    {
        _owner.WindowState = _owner.WindowState == FormWindowState.Maximized
            ? FormWindowState.Normal
            : FormWindowState.Maximized;
    }

    private void PaintMaximizeGlyph(Graphics g, Rectangle bounds, Color color)
    {
        if (_owner.WindowState == FormWindowState.Maximized)
        {
            Glyphs.DrawRestoreGlyph(g, bounds, color);
        }
        else
        {
            Glyphs.DrawMaximizeGlyph(g, bounds, color);
        }
    }

    private void OnBackgroundMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        NativeMethods.ReleaseCapture();
        NativeMethods.SendMessage(_owner.Handle, NativeMethods.WM_NCLBUTTONDOWN, (IntPtr)NativeMethods.HTCAPTION, IntPtr.Zero);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        using var borderPen = new Pen(Theme.TitleBarBorder, 1f);
        e.Graphics.DrawLine(borderPen, 0, Height - 1, Width, Height - 1);

        var logoBounds = new Rectangle(16, (Height - 16) / 2, 16, 16);
        Glyphs.DrawWaveform(e.Graphics, logoBounds, Theme.Accent);
    }
}

internal static class NativeMethods
{
    public const int WM_NCLBUTTONDOWN = 0xA1;
    public const int HTCAPTION = 0x2;

    [DllImport("user32.dll")]
    public static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}
