namespace VolumeManager.Models;

public static class AudioTargetOption
{
    public const string MasterKey = "@master";

    public const string UnassignedKey = "";

    public const string MasterDisplayName = "Master (System)";
    public const string UnassignedDisplayName = "(unassigned)";

    public static string Normalize(string? rawText)
    {
        if (string.IsNullOrWhiteSpace(rawText))
        {
            return UnassignedKey;
        }

        string text = rawText.Trim();

        if (text.Equals(MasterDisplayName, StringComparison.OrdinalIgnoreCase) ||
            text.Equals(MasterKey, StringComparison.OrdinalIgnoreCase))
        {
            return MasterKey;
        }

        if (text.Equals(UnassignedDisplayName, StringComparison.OrdinalIgnoreCase))
        {
            return UnassignedKey;
        }

        if (text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            text = text[..^4];
        }

        return text;
    }
}