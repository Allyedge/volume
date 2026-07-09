using System.IO.Ports;

using VolumeManager.Models;

namespace VolumeManager.Services.Serial;

public sealed class SerialDeviceService : IDisposable
{
    private const int DefaultBaudRate = 115200;

    private SerialPort? _port;
    private CancellationTokenSource? _cts;

    public event Action<PotSnapshot>? SnapshotReceived;
    public event Action<string>? RawLineReceived;
    public event Action<string>? StatusChanged;

    public bool IsConnected => _port?.IsOpen == true;

    public static string[] GetPortNames()
    {
        return SerialPort
            .GetPortNames()
            .OrderBy(portName => portName)
            .ToArray();
    }

    public void Connect(string portName, int baudRate = DefaultBaudRate)
    {
        Disconnect();

        _cts = new CancellationTokenSource();

        _port = CreatePort(portName, baudRate);

        _port.Open();

        StatusChanged?.Invoke($"Connected to {portName}");

        _ = Task.Run(() => ReadLoop(_cts.Token));
    }

    public void Disconnect()
    {
        bool wasConnected = IsConnected;

        try
        {
            _cts?.Cancel();

            if (_port is { IsOpen: true })
            {
                _port.Close();
            }

            _port?.Dispose();
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (wasConnected)
            {
                StatusChanged?.Invoke($"Disconnect error: {ex.Message}");
            }
        }
        finally
        {
            _port = null;

            _cts?.Dispose();
            _cts = null;

            if (wasConnected)
            {
                StatusChanged?.Invoke("Disconnected");
            }
        }
    }

    private static SerialPort CreatePort(string portName, int baudRate)
    {
        return new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
        {
            NewLine = "\n",
            ReadTimeout = 500,
            DtrEnable = true,
            RtsEnable = false
        };
    }

    private void ReadLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            var currentPort = _port;

            if (currentPort is null || !currentPort.IsOpen)
            {
                return;
            }

            try
            {
                string line = currentPort.ReadLine().Trim();

                if (line.Length == 0)
                {
                    continue;
                }

                RawLineReceived?.Invoke(line);

                if (PotLineParser.TryParse(line, out var snapshot) && snapshot is not null)
                {
                    SnapshotReceived?.Invoke(snapshot);
                }
            }
            catch (TimeoutException)
            {
                continue;
            }
            catch (InvalidOperationException)
            {
                StatusChanged?.Invoke("Serial port closed.");
                return;
            }
            catch (IOException ex)
            {
                StatusChanged?.Invoke($"Serial IO error: {ex.Message}");
                return;
            }
            catch (Exception ex)
            {
                StatusChanged?.Invoke($"Serial error: {ex.Message}");
            }
        }
    }

    public void Dispose()
    {
        Disconnect();
    }
}
