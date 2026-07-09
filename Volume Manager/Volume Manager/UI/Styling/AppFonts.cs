using System.Drawing.Text;
using System.Reflection;
using System.Runtime.InteropServices;

namespace VolumeManager.UI.Styling;

public static class AppFonts
{
    // GDI+ reads embedded font bytes lazily from this unmanaged buffer for as long as
    // fonts built from it are alive, so the allocation is kept for the process lifetime
    // rather than freed after AddMemoryFont returns.
    private static readonly PrivateFontCollection Collection = new();

    private static readonly FontFamily HeadingRegular = LoadFamily("SpaceGrotesk-Regular.ttf") ?? FontFamily.GenericSansSerif;
    private static readonly FontFamily HeadingMedium = LoadFamily("SpaceGrotesk-Medium.ttf") ?? HeadingRegular;
    private static readonly FontFamily HeadingBold = LoadFamily("SpaceGrotesk-Bold.ttf") ?? HeadingRegular;
    private static readonly FontFamily MonoRegular = LoadFamily("IBMPlexMono-Regular.ttf") ?? FontFamily.GenericMonospace;
    private static readonly FontFamily MonoMedium = LoadFamily("IBMPlexMono-Medium.ttf") ?? MonoRegular;

    private static readonly Dictionary<(FontFamily, float, FontStyle), Font> Cache = new();

    public static Font Heading(float pixelSize, FontStyle style = FontStyle.Regular) => Get(HeadingRegular, pixelSize, style);

    public static Font HeadingMediumWeight(float pixelSize, FontStyle style = FontStyle.Regular) => Get(HeadingMedium, pixelSize, style);

    public static Font HeadingSemibold(float pixelSize, FontStyle style = FontStyle.Regular) => Get(HeadingMedium, pixelSize, style);

    public static Font HeadingBoldWeight(float pixelSize, FontStyle style = FontStyle.Regular) => Get(HeadingBold, pixelSize, style);

    public static Font Mono(float pixelSize, FontStyle style = FontStyle.Regular) => Get(MonoRegular, pixelSize, style);

    public static Font MonoMediumWeight(float pixelSize, FontStyle style = FontStyle.Regular) => Get(MonoMedium, pixelSize, style);

    private static Font Get(FontFamily family, float pixelSize, FontStyle style)
    {
        var key = (family, pixelSize, style);

        if (Cache.TryGetValue(key, out Font? font))
        {
            return font;
        }

        font = new Font(family, pixelSize, style, GraphicsUnit.Pixel);
        Cache[key] = font;

        return font;
    }

    private static FontFamily? LoadFamily(string resourceName)
    {
        try
        {
            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);

            if (stream is null)
            {
                return null;
            }

            byte[] bytes = new byte[stream.Length];
            stream.ReadExactly(bytes);

            IntPtr buffer = Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes, 0, buffer, bytes.Length);

            Collection.AddMemoryFont(buffer, bytes.Length);

            return Collection.Families[^1];
        }
        catch
        {
            return null;
        }
    }
}
