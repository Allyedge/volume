using System.Text.Json;

using VolumeManager.Models;

namespace VolumeManager.Configuration;

public sealed class PotMappingConfig
{
    public string Pot0Target { get; set; } = AudioTargetOption.MasterKey;
    public string Pot1Target { get; set; } = AudioTargetOption.UnassignedKey;
    public string Pot2Target { get; set; } = AudioTargetOption.UnassignedKey;

    public string? LastPort { get; set; }

    public bool AdvancedExpanded { get; set; }

    public int? LastPot0 { get; set; }
    public int? LastPot1 { get; set; }
    public int? LastPot2 { get; set; }

    private static string ConfigPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Volume Manager",
        "pot-mapping.json");

    public static PotMappingConfig Load()
    {
        try
        {
            string path = ConfigPath;

            if (!File.Exists(path))
            {
                return new PotMappingConfig();
            }

            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<PotMappingConfig>(json) ?? new PotMappingConfig();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new PotMappingConfig();
        }
    }

    public void Save()
    {
        try
        {
            string path = ConfigPath;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(path, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return;
        }
    }
}
