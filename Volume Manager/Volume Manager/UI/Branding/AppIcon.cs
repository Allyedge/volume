using System.Reflection;

namespace VolumeManager.UI.Branding;

public static class AppIcon
{
    public static Icon Create()
    {
        Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("AppIcon.ico");

        if (stream is null)
        {
            return (Icon)SystemIcons.Application.Clone();
        }

        using (stream)
        {
            using var icon = new Icon(stream);
            return (Icon)icon.Clone();
        }
    }
}
