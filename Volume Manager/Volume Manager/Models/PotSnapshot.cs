namespace VolumeManager.Models;

public sealed record PotSnapshot(
    int RawPot0,
    int RawPot1,
    int RawPot2,
    int Pot0,
    int Pot1,
    int Pot2,
    DateTimeOffset Timestamp
);