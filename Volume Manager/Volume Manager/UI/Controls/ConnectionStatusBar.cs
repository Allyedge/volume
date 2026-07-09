using System.Drawing.Drawing2D;

using VolumeManager.UI.Drawing;
using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Controls;

public sealed class ConnectionStatusBar : Panel
{
    private const int DotSize = 7;

    private readonly Label _statusLabel;
    private readonly Label _captionLabel;
    private readonly FlatButton _advancedButton;

    private Color _dotColor = Theme.StatusDisconnected;
    private bool _expanded;

    public event Action? AdvancedToggled;

    public ConnectionStatusBar()
    {
        Height = 57;
        BackColor = Theme.WindowBackground;
        DoubleBuffered = true;

        _statusLabel = new Label
        {
            AutoSize = true,
            BackColor = Color.Transparent,
            Font = AppFonts.HeadingMediumWeight(13.5f),
            ForeColor = Theme.TextTitle,
            Text = "Disconnected"
        };

        _captionLabel = new Label
        {
            AutoSize = true,
            BackColor = Color.Transparent,
            Font = AppFonts.Mono(12.5f),
            ForeColor = Theme.TextTertiary,
            Text = string.Empty
        };

        _advancedButton = new FlatButton
        {
            Kind = FlatButtonKind.Ghost,
            Text = "Advanced",
            Height = 30,
            GlyphSize = 8,
            GlyphAfterText = true,
            Font = AppFonts.HeadingMediumWeight(12.5f)
        };
        _advancedButton.Glyph = (g, bounds, color) => Glyphs.DrawChevron(g, bounds, color, _expanded);
        _advancedButton.Width = TextRenderer.MeasureText("Advanced", _advancedButton.Font).Width + 8 + 14 + 24;
        _advancedButton.Click += (_, _) =>
        {
            _expanded = !_expanded;
            _advancedButton.Invalidate();
            AdvancedToggled?.Invoke();
        };

        Controls.Add(_statusLabel);
        Controls.Add(_captionLabel);
        Controls.Add(_advancedButton);

        Resize += (_, _) => PositionChildren();
        PositionChildren();
    }

    public void SetState(bool connected, string caption)
    {
        _dotColor = connected ? Theme.StatusConnected : Theme.StatusDisconnected;
        _statusLabel.Text = connected ? "Connected" : "Disconnected";
        _captionLabel.Text = caption;

        Invalidate();
        PositionChildren();
    }

    private void PositionChildren()
    {
        int centerY = Height / 2;
        int x = 24 + DotSize + 9;

        _statusLabel.Location = new Point(x, centerY - _statusLabel.Height / 2);
        x += _statusLabel.Width + 9;

        _captionLabel.Location = new Point(x, centerY - _captionLabel.Height / 2);

        _advancedButton.Location = new Point(Width - 24 - _advancedButton.Width, centerY - _advancedButton.Height / 2);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var borderPen = new Pen(Theme.StatusStripBorder, 1f);
        g.DrawLine(borderPen, 0, Height - 1, Width, Height - 1);

        int centerY = Height / 2;
        var dotRect = new Rectangle(24, centerY - DotSize / 2, DotSize, DotSize);

        for (int i = 3; i >= 1; i--)
        {
            int glow = DotSize + i * 4;
            var glowRect = new Rectangle(24 - (glow - DotSize) / 2, centerY - glow / 2, glow, glow);

            using var glowBrush = new SolidBrush(Color.FromArgb(14 - i * 3, _dotColor));
            g.FillEllipse(glowBrush, glowRect);
        }

        using var dotBrush = new SolidBrush(_dotColor);
        g.FillEllipse(dotBrush, dotRect);
    }
}
