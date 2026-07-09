using System.Drawing.Drawing2D;

using VolumeManager.Models;
using VolumeManager.UI.Drawing;
using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Controls;

public sealed class ChannelRow : Panel
{
    private enum TileKind
    {
        Empty,
        Master,
        App
    }

    private const int Gap = 18;
    private const int IconSize = 42;
    private const int NameColumnWidth = 150;
    private const int MuteButtonSize = 30;

    private readonly int _channelNumber;
    private readonly bool _showBottomBorder;

    private readonly Panel _iconTile;
    private readonly Panel _infoPanel;
    private readonly Label _nameLabel;
    private readonly Label _subtitleLabel;
    private readonly LevelBar _levelBar;
    private readonly Label _percentLabel;
    private readonly FlatButton _muteButton;
    private readonly FlatButton _assignButton;

    private readonly int _assignButtonWidth;

    private TileKind _tileKind = TileKind.Empty;
    private char _appInitial = '?';
    private string _targetKey = AudioTargetOption.UnassignedKey;
    private bool _muted;
    private IReadOnlyList<string> _pickerOptions = [];

    public event Action<string>? TargetSelected;
    public event Action<bool>? MuteToggled;

    public ChannelRow(int channelNumber, bool showBottomBorder)
    {
        _channelNumber = channelNumber;
        _showBottomBorder = showBottomBorder;

        Height = 78;
        BackColor = Theme.WindowBackground;
        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        DoubleBuffered = true;

        _iconTile = new Panel { Size = new Size(IconSize, IconSize), BackColor = Color.Transparent };
        _iconTile.Paint += PaintIconTile;

        _nameLabel = new Label
        {
            AutoSize = true,
            BackColor = Color.Transparent,
            Font = AppFonts.HeadingSemibold(14.5f),
            ForeColor = Theme.TextPrimary
        };

        _subtitleLabel = new Label
        {
            AutoSize = true,
            BackColor = Color.Transparent,
            Font = AppFonts.Mono(11.5f),
            ForeColor = Theme.TextTertiary
        };

        _infoPanel = new Panel { Cursor = Cursors.Hand, BackColor = Color.Transparent };
        _infoPanel.Controls.Add(_nameLabel);
        _infoPanel.Controls.Add(_subtitleLabel);
        _infoPanel.Click += (_, _) => OpenPicker(_infoPanel);
        _nameLabel.Click += (_, _) => OpenPicker(_infoPanel);
        _subtitleLabel.Click += (_, _) => OpenPicker(_infoPanel);

        _levelBar = new LevelBar();

        _percentLabel = new Label
        {
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.Transparent,
            Font = AppFonts.Mono(13f),
            ForeColor = Theme.TextSecondaryBright,
            Width = 36,
            Height = 18
        };

        _muteButton = new FlatButton
        {
            Kind = FlatButtonKind.Ghost,
            Size = new Size(MuteButtonSize, MuteButtonSize),
            GlyphSize = 14
        };
        _muteButton.Glyph = (g, bounds, color) => Glyphs.DrawSpeaker(g, bounds, color, _muted);
        _muteButton.Click += (_, _) =>
        {
            SetMutedVisual(!_muted);
            MuteToggled?.Invoke(_muted);
        };

        _assignButton = new FlatButton
        {
            Kind = FlatButtonKind.AccentGhost,
            Text = "Assign app",
            Font = AppFonts.HeadingSemibold(12f),
            Height = 30
        };
        _assignButton.Click += (_, _) => OpenPicker(_assignButton);
        _assignButtonWidth = TextRenderer.MeasureText("Assign app", _assignButton.Font).Width + 26;
        _assignButton.Width = _assignButtonWidth;

        Controls.Add(_iconTile);
        Controls.Add(_infoPanel);
        Controls.Add(_levelBar);
        Controls.Add(_percentLabel);
        Controls.Add(_muteButton);
        Controls.Add(_assignButton);

        Resize += (_, _) => PositionChildren();

        SetTarget(AudioTargetOption.UnassignedKey);
    }

    public void SetOptions(IReadOnlyList<string> options)
    {
        _pickerOptions = options;
    }

    public void SetTarget(string targetKey)
    {
        _targetKey = targetKey;

        if (targetKey == AudioTargetOption.MasterKey)
        {
            _tileKind = TileKind.Master;
            _nameLabel.Text = "Master";
            _nameLabel.ForeColor = Theme.TextPrimary;
            _subtitleLabel.Text = $"CH {_channelNumber} · system";
        }
        else if (string.IsNullOrEmpty(targetKey))
        {
            _tileKind = TileKind.Empty;
            _nameLabel.Text = "Not assigned";
            _nameLabel.ForeColor = Theme.TextTertiary;
            _subtitleLabel.Text = $"CH {_channelNumber}";
        }
        else
        {
            _tileKind = TileKind.App;
            _appInitial = char.ToUpperInvariant(targetKey[0]);
            _nameLabel.Text = targetKey;
            _nameLabel.ForeColor = Theme.TextPrimary;
            _subtitleLabel.Text = $"CH {_channelNumber} · app";
        }

        bool assigned = _tileKind != TileKind.Empty;

        _levelBar.Empty = !assigned;
        _muteButton.Visible = assigned;
        _assignButton.Visible = !assigned;
        SetMutedVisual(false);

        if (!assigned)
        {
            _levelBar.SetValueInstant(0);
            _percentLabel.Text = "—";
            _percentLabel.ForeColor = Theme.TextTertiaryDim;
        }
        else
        {
            _percentLabel.ForeColor = Theme.TextSecondaryBright;
        }

        _iconTile.Invalidate();
        PositionChildren();
    }

    public void SetVolume(int normalized)
    {
        if (_tileKind == TileKind.Empty)
        {
            return;
        }

        _levelBar.Value = normalized;
        _percentLabel.Text = $"{normalized / 10}%";
    }

    public void SetMuted(bool muted)
    {
        SetMutedVisual(muted);
    }

    private void SetMutedVisual(bool muted)
    {
        _muted = muted;
        _muteButton.Toggled = muted;
        _muteButton.Invalidate();
    }

    private void OpenPicker(Control anchor)
    {
        if (_pickerOptions.Count == 0)
        {
            return;
        }

        var popup = new TargetPickerPopup(_pickerOptions);
        popup.OptionSelected += displayText => TargetSelected?.Invoke(displayText);

        Point screenPoint = anchor.PointToScreen(new Point(0, anchor.Height + 4));
        popup.ShowAt(FindForm()!, screenPoint);
    }

    private void PositionChildren()
    {
        int centerY = Height / 2;

        _iconTile.Location = new Point(0, (Height - IconSize) / 2);

        int infoX = IconSize + Gap;
        _infoPanel.Location = new Point(infoX, 0);
        _infoPanel.Size = new Size(NameColumnWidth, Height);
        _nameLabel.Location = new Point(0, centerY - _nameLabel.Height - 1);
        _subtitleLabel.Location = new Point(0, centerY + 1);

        bool assigned = _tileKind != TileKind.Empty;
        int trailingWidth = assigned ? MuteButtonSize : _assignButtonWidth;
        int trailingX = Width - trailingWidth;

        if (assigned)
        {
            _muteButton.Location = new Point(trailingX, (Height - MuteButtonSize) / 2);
        }
        else
        {
            _assignButton.Location = new Point(trailingX, (Height - _assignButton.Height) / 2);
        }

        int middleX = infoX + NameColumnWidth + Gap;
        int middleWidth = Math.Max(40, trailingX - Gap - middleX);

        _percentLabel.Location = new Point(middleX + middleWidth - _percentLabel.Width, (Height - _percentLabel.Height) / 2);

        int levelBarWidth = Math.Max(20, middleWidth - _percentLabel.Width - 14);
        _levelBar.Location = new Point(middleX, centerY - 3);
        _levelBar.Size = new Size(levelBarWidth, 6);
    }

    private void PaintIconTile(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var bounds = new Rectangle(0, 0, IconSize - 1, IconSize - 1);

        (Color background, Color border, bool dashed) = _tileKind switch
        {
            TileKind.Master => (Theme.TileMasterBackground, Theme.TileMasterBorder, false),
            TileKind.App => (Theme.TileAppBackground, Theme.TileAppBorder, false),
            _ => (Theme.TileEmptyBackground, Theme.TileEmptyBorder, true)
        };

        using GraphicsPath path = Theme.RoundedRect(bounds, Theme.TileRadius);

        using (var backgroundBrush = new SolidBrush(background))
        {
            g.FillPath(backgroundBrush, path);
        }

        using (var borderPen = new Pen(border, 1f))
        {
            if (dashed)
            {
                borderPen.DashStyle = DashStyle.Dash;
            }

            g.DrawPath(borderPen, path);
        }

        switch (_tileKind)
        {
            case TileKind.Master:
            {
                var glyphBounds = new Rectangle(12, 12, 18, 18);
                Glyphs.DrawSpeaker(g, glyphBounds, Theme.Accent);
                break;
            }

            case TileKind.App:
            {
                Font font = AppFonts.HeadingBoldWeight(14f);
                string initial = _appInitial.ToString();
                Size textSize = TextRenderer.MeasureText(g, initial, font, Size.Empty, TextFormatFlags.NoPadding);
                var textBounds = new Rectangle((IconSize - textSize.Width) / 2, (IconSize - textSize.Height) / 2, textSize.Width, textSize.Height);
                TextRenderer.DrawText(g, initial, font, textBounds, Theme.TextSecondaryBright, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                break;
            }

            case TileKind.Empty:
            {
                var glyphBounds = new Rectangle(14, 14, 14, 14);
                Glyphs.DrawPlus(g, glyphBounds, Theme.TextLog);
                break;
            }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (_showBottomBorder)
        {
            using var pen = new Pen(Theme.RowBorder, 1f);
            e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
        }
    }
}
