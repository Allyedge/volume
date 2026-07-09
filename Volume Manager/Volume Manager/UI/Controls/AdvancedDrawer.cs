using System.Drawing.Drawing2D;

using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Controls;

public sealed class AdvancedDrawer : Panel
{
    public const int RowHeight = 30;
    public const int LogHeight = 64;
    public const int PreferredHeight = 18 + RowHeight + 14 + LogHeight + 22;

    public ComboBox PortComboBox { get; }
    public TextBox RawLogBox { get; }

    private readonly FlatButton _rescanButton;
    private readonly FlatButton _connectButton;
    private readonly Label _baudLabel;
    private readonly Panel _logContainer;

    public event Action? RescanRequested;
    public event Action? ConnectClicked;

    public AdvancedDrawer()
    {
        BackColor = Theme.DrawerBackground;
        DoubleBuffered = true;
        Padding = new Padding(24, 18, 24, 22);

        PortComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = Theme.FieldBackground,
            ForeColor = Theme.TextSecondaryBright,
            Font = AppFonts.Mono(12.5f),
            Width = 120,
            Height = RowHeight,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 22
        };
        PortComboBox.DrawItem += DrawPortItem;

        _rescanButton = new FlatButton
        {
            Kind = FlatButtonKind.Ghost,
            Text = "Rescan",
            Font = AppFonts.HeadingMediumWeight(12.5f),
            Height = RowHeight
        };
        _rescanButton.Width = TextRenderer.MeasureText("Rescan", _rescanButton.Font).Width + 24;
        _rescanButton.Click += (_, _) => RescanRequested?.Invoke();

        _connectButton = new FlatButton
        {
            Kind = FlatButtonKind.Primary,
            Text = "Connect",
            Font = AppFonts.HeadingSemibold(12.5f),
            Height = RowHeight,
            Width = 88
        };
        _connectButton.Click += (_, _) => ConnectClicked?.Invoke();

        _baudLabel = new Label
        {
            AutoSize = true,
            BackColor = Color.Transparent,
            Font = AppFonts.Mono(11.5f),
            ForeColor = Theme.TextTertiaryDim,
            Text = "baud 115200"
        };

        _logContainer = new Panel { BackColor = Theme.LogBackground };
        _logContainer.Paint += PaintLogBorder;

        RawLogBox = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Theme.LogBackground,
            ForeColor = Theme.TextLog,
            Font = AppFonts.Mono(11f)
        };

        _logContainer.Controls.Add(RawLogBox);

        Controls.Add(PortComboBox);
        Controls.Add(_rescanButton);
        Controls.Add(_connectButton);
        Controls.Add(_baudLabel);
        Controls.Add(_logContainer);

        Resize += (_, _) => PositionChildren();
        PositionChildren();
    }

    public void SetConnected(bool connected)
    {
        _connectButton.Kind = connected ? FlatButtonKind.Ghost : FlatButtonKind.Primary;
        _connectButton.Text = connected ? "Disconnect" : "Connect";
        _connectButton.Invalidate();
    }

    private void PositionChildren()
    {
        int contentWidth = Math.Max(0, Width - Padding.Left - Padding.Right);
        int rowY = Padding.Top;
        int x = Padding.Left;

        PortComboBox.Location = new Point(x, rowY);
        x += PortComboBox.Width + 10;

        _rescanButton.Location = new Point(x, rowY);
        x += _rescanButton.Width + 10;

        _connectButton.Location = new Point(x, rowY);

        _baudLabel.Location = new Point(Padding.Left + contentWidth - _baudLabel.Width, rowY + (RowHeight - _baudLabel.Height) / 2);

        int logY = rowY + RowHeight + 14;
        _logContainer.Location = new Point(Padding.Left, logY);
        _logContainer.Size = new Size(contentWidth, LogHeight);

        RawLogBox.Location = new Point(11, 8);
        RawLogBox.Size = new Size(Math.Max(10, _logContainer.Width - 22), Math.Max(10, _logContainer.Height - 16));
    }

    private void DrawPortItem(object? sender, DrawItemEventArgs e)
    {
        Color background = e.State.HasFlag(DrawItemState.Selected) ? Theme.HoverOverlay : Theme.FieldBackground;

        using (var backBrush = new SolidBrush(background))
        {
            e.Graphics.FillRectangle(backBrush, e.Bounds);
        }

        if (e.Index >= 0)
        {
            string text = PortComboBox.Items[e.Index]?.ToString() ?? string.Empty;
            TextRenderer.DrawText(e.Graphics, text, PortComboBox.Font, e.Bounds, Theme.TextSecondaryBright, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
        }
    }

    private void PaintLogBorder(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var bounds = new Rectangle(0, 0, _logContainer.Width - 1, _logContainer.Height - 1);

        using GraphicsPath path = Theme.RoundedRect(bounds, Theme.ButtonRadius);
        using var borderPen = new Pen(Theme.LogBorder, 1f);
        g.DrawPath(borderPen, path);
    }
}
