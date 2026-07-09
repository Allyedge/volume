using System.Globalization;

using VolumeManager.Models;

namespace VolumeManager.Services.Serial;

public static class PotLineParser
{
    private const int AdcMax = 4095;
    private const int NormalizedMax = 1000;

    public static bool TryParse(string line, out PotSnapshot? snapshot)
    {
        snapshot = null;

        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        line = line.Trim();

        var parts = line.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length != 3)
        {
            return false;
        }

        int? p0 = null;
        int? p1 = null;
        int? p2 = null;

        foreach (string part in parts)
        {
            string[] keyValue = part.Split('=', 2, StringSplitOptions.TrimEntries);

            if (keyValue.Length != 2)
            {
                return false;
            }

            string key = keyValue[0];
            string valueText = keyValue[1];

            if (!int.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                return false;
            }

            value = Math.Clamp(value, 0, AdcMax);

            switch (key)
            {
                case "P0":
                    p0 = value;
                    break;

                case "P1":
                    p1 = value;
                    break;

                case "P2":
                    p2 = value;
                    break;

                default:
                    return false;
            }
        }

        if (p0 is null || p1 is null || p2 is null)
        {
            return false;
        }

        snapshot = new PotSnapshot(
            RawPot0: p0.Value,
            RawPot1: p1.Value,
            RawPot2: p2.Value,
            Pot0: NormalizeAdc(p0.Value),
            Pot1: NormalizeAdc(p1.Value),
            Pot2: NormalizeAdc(p2.Value),
            Timestamp: DateTimeOffset.Now
        );

        return true;
    }

    private static int NormalizeAdc(int raw)
    {
        return Math.Clamp(raw * NormalizedMax / AdcMax, 0, NormalizedMax);
    }
}