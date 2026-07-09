using System.Drawing.Drawing2D;

namespace VolumeManager.UI.Styling;

public static class Theme
{
    public static readonly Color WindowBackground = FromHex("#0b0b0d");
    public static readonly Color WindowBorder = FromHex("#22222a");

    public static readonly Color TitleBarBorder = FromHex("#1a1a20");
    public static readonly Color StatusStripBorder = FromHex("#16161b");
    public static readonly Color RowBorder = FromHex("#14141a");

    public static readonly Color DrawerBackground = FromHex("#09090a");
    public static readonly Color LogBackground = FromHex("#0d0d10");
    public static readonly Color LogBorder = FromHex("#1a1a20");
    public static readonly Color FieldBackground = FromHex("#14141a");

    public static readonly Color TileMasterBackground = FromHex("#1b1421");
    public static readonly Color TileMasterBorder = FromHex("#382a4a");
    public static readonly Color TileAppBackground = FromHex("#15151a");
    public static readonly Color TileAppBorder = FromHex("#22222a");
    public static readonly Color TileEmptyBackground = FromHex("#111114");
    public static readonly Color TileEmptyBorder = FromHex("#24242c");

    public static readonly Color LevelTrack = FromHex("#18181d");
    public static readonly Color LevelTrackEmpty = FromHex("#14141a");

    public static readonly Color BorderGhost = FromHex("#22222a");
    public static readonly Color BorderAccent = FromHex("#2a2038");

    public static readonly Color TextPrimary = FromHex("#f4f4f6");
    public static readonly Color TextTitle = FromHex("#e8e8ea");
    public static readonly Color TextSecondary = FromHex("#8d8d96");
    public static readonly Color TextSecondaryBright = FromHex("#c7c7cf");
    public static readonly Color TextTertiary = FromHex("#5c5c66");
    public static readonly Color TextTertiaryDim = FromHex("#43434c");
    public static readonly Color TextLog = FromHex("#3c3c46");

    public static readonly Color Accent = FromHex("#8b5cf6");
    public static readonly Color AccentHover = FromHex("#a67bfa");
    public static readonly Color AccentPressed = FromHex("#7c4deb");
    public static readonly Color AccentText = FromHex("#0b0b0d");

    public static readonly Color StatusConnected = FromHex("#22d3a9");
    public static readonly Color StatusDisconnected = FromHex("#5c5c66");

    public static readonly Color CloseHoverBackground = FromHex("#c42b1c");

    public static readonly Color HoverOverlay = Color.FromArgb(10, 255, 255, 255);
    public static readonly Color PressedOverlay = Color.FromArgb(18, 255, 255, 255);

    public const int WindowRadius = 12;
    public const int CardRadius = 11;
    public const int TileRadius = 9;
    public const int ButtonRadius = 7;
    public const int BadgeRadius = 6;

    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();

        if (radius <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        int d = radius * 2;

        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        return path;
    }

    private static Color FromHex(string hex)
    {
        hex = hex.TrimStart('#');

        byte r = Convert.ToByte(hex[..2], 16);
        byte g = Convert.ToByte(hex[2..4], 16);
        byte b = Convert.ToByte(hex[4..6], 16);

        return Color.FromArgb(r, g, b);
    }
}
