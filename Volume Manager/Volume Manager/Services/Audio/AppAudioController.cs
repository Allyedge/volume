using System.Diagnostics;
using NAudio.CoreAudioApi;

using VolumeManager.Models;

namespace VolumeManager.Services.Audio;

public sealed class AppAudioController : IDisposable
{
    private readonly MMDeviceEnumerator _enumerator = new();
    private readonly object _sync = new();

    public IReadOnlyList<string> GetActiveAppNames()
    {
        var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

        lock (_sync)
        {
            try
            {
                using MMDevice? device = TryGetDefaultRenderDevice();

                if (device is null)
                {
                    return [];
                }

                var sessions = device.AudioSessionManager.Sessions;

                for (int i = 0; i < sessions.Count; i++)
                {
                    try
                    {
                        using AudioSessionControl session = sessions[i];

                        if (session.IsSystemSoundsSession)
                        {
                            continue;
                        }

                        string? name = TryGetProcessName(session);

                        if (name is not null)
                        {
                            names.Add(name);
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            catch
            {
                return [];
            }
        }

        return names.ToArray();
    }

    public bool ApplyVolume(string targetKey, double normalizedVolume)
    {
        if (string.IsNullOrEmpty(targetKey))
        {
            return false;
        }

        float volume = (float)Math.Clamp(normalizedVolume, 0d, 1d);

        lock (_sync)
        {
            try
            {
                using MMDevice? device = TryGetDefaultRenderDevice();

                if (device is null)
                {
                    return false;
                }

                if (targetKey == AudioTargetOption.MasterKey)
                {
                    device.AudioEndpointVolume.MasterVolumeLevelScalar = volume;
                    return true;
                }

                bool applied = false;
                var sessions = device.AudioSessionManager.Sessions;

                for (int i = 0; i < sessions.Count; i++)
                {
                    try
                    {
                        using AudioSessionControl session = sessions[i];

                        if (session.IsSystemSoundsSession)
                        {
                            continue;
                        }

                        string? name = TryGetProcessName(session);

                        if (name is null || !name.Equals(targetKey, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        session.SimpleAudioVolume.Volume = volume;
                        applied = true;
                    }
                    catch
                    {
                        continue;
                    }
                }

                return applied;
            }
            catch
            {
                return false;
            }
        }
    }

    public bool SetMute(string targetKey, bool muted)
    {
        if (string.IsNullOrEmpty(targetKey))
        {
            return false;
        }

        lock (_sync)
        {
            try
            {
                using MMDevice? device = TryGetDefaultRenderDevice();

                if (device is null)
                {
                    return false;
                }

                if (targetKey == AudioTargetOption.MasterKey)
                {
                    device.AudioEndpointVolume.Mute = muted;
                    return true;
                }

                bool applied = false;
                var sessions = device.AudioSessionManager.Sessions;

                for (int i = 0; i < sessions.Count; i++)
                {
                    try
                    {
                        using AudioSessionControl session = sessions[i];

                        if (session.IsSystemSoundsSession)
                        {
                            continue;
                        }

                        string? name = TryGetProcessName(session);

                        if (name is null || !name.Equals(targetKey, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        session.SimpleAudioVolume.Mute = muted;
                        applied = true;
                    }
                    catch
                    {
                        continue;
                    }
                }

                return applied;
            }
            catch
            {
                return false;
            }
        }
    }

    private MMDevice? TryGetDefaultRenderDevice()
    {
        try
        {
            return _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        }
        catch
        {
            return null;
        }
    }

    private static string? TryGetProcessName(AudioSessionControl session)
    {
        try
        {
            uint processId = session.GetProcessID;

            if (processId == 0)
            {
                return null;
            }

            using Process process = Process.GetProcessById((int)processId);
            return process.ProcessName;
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _enumerator.Dispose();
        }
    }
}
