using System.Drawing.Drawing2D;

using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Controls;

public sealed class TargetPickerPopup : Form
{
    private const int ItemHeight = 32;
    private const int ItemInset = 6;

    private readonly List<string> _options;
    private readonly Font _optionFont = AppFonts.Heading(12.5f);

    private int _hoveredIndex = -1;

    public event Action<string>? OptionSelected;

    public TargetPickerPopup(IReadOnlyList<string> options)
    {
        _options = options.ToList();

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        BackColor = Theme.FieldBackground;
        KeyPreview = true;

        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

        int textWidth = _options.Count == 0 ? 0 : _options.Max(option => TextRenderer.MeasureText(option, _optionFont).Width);
        Width = Math.Clamp(textWidth + ItemInset * 2 + 24, 170, 280);
        Height = ItemInset * 2 + ItemHeight * Math.Max(1, _options.Count);

        MouseMove += OnMouseMove;
        MouseLeave += (_, _) => { _hoveredIndex = -1; Invalidate(); };
        MouseClick += OnMouseClick;
        Deactivate += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    protected override CreateParams CreateParams
    {
        get
        {
            const int CS_DROPSHADOW = 0x00020000;
            CreateParams cp = base.CreateParams;
            cp.ClassStyle |= CS_DROPSHADOW;
            return cp;
        }
    }

    public void ShowAt(IWin32Window owner, Point screenLocation)
    {
        Rectangle workingArea = Screen.FromPoint(screenLocation).WorkingArea;

        int x = Math.Min(screenLocation.X, workingArea.Right - Width);
        int y = Math.Min(screenLocation.Y, workingArea.Bottom - Height);

        Location = new Point(Math.Max(workingArea.Left, x), Math.Max(workingArea.Top, y));

        Show(owner);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Region = new Region(Theme.RoundedRect(new Rectangle(0, 0, Width, Height), Theme.ButtonRadius));
    }

    private void OnMouseMove(object? sender, MouseEventArgs e)
    {
        int index = HitTest(e.Location);

        if (index == _hoveredIndex)
        {
            return;
        }

        _hoveredIndex = index;
        Invalidate();
    }

    private void OnMouseClick(object? sender, MouseEventArgs e)
    {
        int index = HitTest(e.Location);

        if (index < 0)
        {
            return;
        }

        OptionSelected?.Invoke(_options[index]);
        Close();
    }

    private int HitTest(Point location)
    {
        if (location.X < ItemInset || location.X > Width - ItemInset)
        {
            return -1;
        }

        int index = (location.Y - ItemInset) / ItemHeight;

        return index >= 0 && index < _options.Count ? index : -1;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);

        using (GraphicsPath path = Theme.RoundedRect(bounds, Theme.ButtonRadius))
        using (var backgroundBrush = new SolidBrush(Theme.FieldBackground))
        using (var borderPen = new Pen(Theme.BorderGhost, 1f))
        {
            g.FillPath(backgroundBrush, path);
            g.DrawPath(borderPen, path);
        }

        for (int i = 0; i < _options.Count; i++)
        {
            var itemRect = new Rectangle(ItemInset, ItemInset + i * ItemHeight, Width - ItemInset * 2, ItemHeight);

            if (i == _hoveredIndex)
            {
                using var hoverBrush = new SolidBrush(Theme.HoverOverlay);
                using GraphicsPath hoverPath = Theme.RoundedRect(itemRect, 5);
                g.FillPath(hoverBrush, hoverPath);
            }

            var textRect = new Rectangle(itemRect.X + 10, itemRect.Y, itemRect.Width - 20, itemRect.Height);

            TextRenderer.DrawText(g, _options[i], _optionFont, textRect, Theme.TextSecondaryBright, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }
}
