using System.Runtime.InteropServices;

using VolumeManager.Configuration;
using VolumeManager.Models;
using VolumeManager.Services.Audio;
using VolumeManager.Services.Serial;
using VolumeManager.UI.Branding;
using VolumeManager.UI.Controls;
using VolumeManager.UI.Styling;

namespace VolumeManager.UI.Forms;

public sealed class MainForm : Form
{
    private const int VolumeChangeThreshold = 3;
    private const int DisplayChangeThreshold = 3;
    private const int ChannelCount = 3;
    private const int FrameInset = 0;
    private const int ResizeBorderThickness = 6;
    private const int ChannelsPanelHeight = 8 + 78 * ChannelCount + 20;

    private const int HTLEFT = 10;
    private const int HTRIGHT = 11;
    private const int WM_NCHITTEST = 0x0084;
    private const int DwmWindowCornerPreference = 33;
    private const int DwmRoundWindowCorner = 2;

    private static readonly TimeSpan AppListRefreshInterval = TimeSpan.FromSeconds(3);

    private readonly SerialDeviceService _serial = new();
    private readonly AppAudioController _audioController = new();
    private readonly PotMappingConfig _mapping = PotMappingConfig.Load();
    private readonly Icon _windowIcon = AppIcon.Create();
    private readonly System.Windows.Forms.Timer _appListRefreshTimer = new() { Interval = (int)AppListRefreshInterval.TotalMilliseconds };

    private readonly TitleBar _titleBar;
    private readonly ConnectionStatusBar _statusBar;
    private readonly Panel _channelsPanel;
    private readonly AdvancedDrawer _drawer;
    private readonly ChannelRow[] _rows = new ChannelRow[ChannelCount];

    private readonly string[] _targetKeys = new string[ChannelCount];
    private readonly bool[] _muted = new bool[ChannelCount];
    private readonly int[] _lastApplied = [-1, -1, -1];
    private readonly int[] _lastDisplayed = [-1, -1, -1];

    private bool _allowClose;
    private bool _drawerExpanded;

    public MainForm()
    {
        _targetKeys[0] = _mapping.Pot0Target;
        _targetKeys[1] = _mapping.Pot1Target;
        _targetKeys[2] = _mapping.Pot2Target;
        _drawerExpanded = _mapping.AdvancedExpanded;

        FormBorderStyle = FormBorderStyle.None;
        BackColor = Theme.WindowBackground;
        Text = "Volume Manager";
        Icon = _windowIcon;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 0);
        Width = 1040;
        DoubleBuffered = true;

        _titleBar = new TitleBar(this);

        _statusBar = new ConnectionStatusBar();
        _statusBar.AdvancedToggled += ToggleAdvancedDrawer;

        int initialContentWidth = Width - FrameInset * 2;

        _channelsPanel = new Panel
        {
            BackColor = Theme.WindowBackground,
            Size = new Size(initialContentWidth, ChannelsPanelHeight)
        };

        for (int i = 0; i < ChannelCount; i++)
        {
            var row = new ChannelRow(i + 1, showBottomBorder: i < ChannelCount - 1)
            {
                Top = 8 + i * 78,
                Left = 24,
                Width = initialContentWidth - 48
            };

            int channelIndex = i;
            row.TargetSelected += displayText => OnTargetSelected(channelIndex, displayText);
            row.MuteToggled += muted => OnMuteToggled(channelIndex, muted);

            _channelsPanel.Controls.Add(row);
            _rows[i] = row;

            row.SetTarget(_targetKeys[i]);
        }

        _drawer = new AdvancedDrawer { Visible = _drawerExpanded };
        _drawer.RescanRequested += RefreshPorts;
        _drawer.ConnectClicked += OnConnectButtonClicked;
        _drawer.SetConnected(false);

        Controls.Add(_drawer);
        Controls.Add(_channelsPanel);
        Controls.Add(_statusBar);
        Controls.Add(_titleBar);

        RestoreLastKnownVolumes();

        Resize += (_, _) => LayoutChrome();

        _serial.StatusChanged += message => SafeUi(() => OnSerialStatusChanged(message));
        _serial.RawLineReceived += line => SafeUi(() => AppendRawLine(line));
        _serial.SnapshotReceived += snapshot =>
        {
            RememberPotVolumes(snapshot);
            ApplyPotVolumes(snapshot);
            SafeUi(() => DisplaySnapshot(snapshot));
        };

        _appListRefreshTimer.Tick += (_, _) => RefreshAppTargets();

        LayoutChrome();

        RefreshPorts();
        RefreshAppTargets();

        _appListRefreshTimer.Start();

        TryAutoConnect();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        int cornerPreference = DwmRoundWindowCorner;
        _ = DwmSetWindowAttribute(Handle, DwmWindowCornerPreference, ref cornerPreference, sizeof(int));
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_NCHITTEST && WindowState == FormWindowState.Normal)
        {
            int x = unchecked((short)(long)m.LParam);
            int y = unchecked((short)((long)m.LParam >> 16));
            Point cursor = PointToClient(new Point(x, y));

            if (cursor.X <= ResizeBorderThickness)
            {
                m.Result = (IntPtr)HTLEFT;
                return;
            }

            if (cursor.X >= ClientSize.Width - ResizeBorderThickness)
            {
                m.Result = (IntPtr)HTRIGHT;
                return;
            }
        }

        base.WndProc(ref m);
    }

    private void LayoutChrome()
    {
        int innerLeft = FrameInset;
        int innerWidth = Math.Max(0, ClientSize.Width - FrameInset * 2);
        int y = FrameInset;

        _titleBar.SetBounds(innerLeft, y, innerWidth, _titleBar.Height);
        y += _titleBar.Height;

        _statusBar.SetBounds(innerLeft, y, innerWidth, _statusBar.Height);
        y += _statusBar.Height;

        _channelsPanel.SetBounds(innerLeft, y, innerWidth, ChannelsPanelHeight);
        y += ChannelsPanelHeight;

        int drawerHeight = _drawerExpanded ? AdvancedDrawer.PreferredHeight : 0;
        _drawer.SetBounds(innerLeft, y, innerWidth, drawerHeight);
        y += drawerHeight;

        int targetHeight = y + FrameInset;

        if (Height != targetHeight)
        {
            Height = targetHeight;
        }
    }


    private void ToggleAdvancedDrawer()
    {
        _drawerExpanded = !_drawerExpanded;
        _drawer.Visible = _drawerExpanded;

        _mapping.AdvancedExpanded = _drawerExpanded;
        _mapping.Save();

        LayoutChrome();
    }

    private void OnConnectButtonClicked()
    {
        if (_serial.IsConnected)
        {
            _serial.Disconnect();
            return;
        }

        if (_drawer.PortComboBox.SelectedItem is not string portName)
        {
            _statusBar.SetState(false, "select a COM port");
            return;
        }

        Connect(portName);
    }

    private void Connect(string portName)
    {
        try
        {
            _serial.Connect(portName);

            _mapping.LastPort = portName;
            _mapping.Save();
        }
        catch (Exception ex)
        {
            _statusBar.SetState(false, ex.Message);
        }
    }

    private void TryAutoConnect()
    {
        string? lastPort = _mapping.LastPort;

        if (string.IsNullOrEmpty(lastPort) || !_drawer.PortComboBox.Items.Contains(lastPort))
        {
            return;
        }

        _drawer.PortComboBox.SelectedItem = lastPort;

        Connect(lastPort);
    }

    private void RefreshPorts()
    {
        ComboBox combo = _drawer.PortComboBox;
        string? previousSelection = combo.SelectedItem as string;

        combo.Items.Clear();

        foreach (string portName in SerialDeviceService.GetPortNames())
        {
            combo.Items.Add(portName);
        }

        if (previousSelection is not null && combo.Items.Contains(previousSelection))
        {
            combo.SelectedItem = previousSelection;
        }
        else if (combo.Items.Count > 0)
        {
            combo.SelectedIndex = 0;
        }

        if (combo.Items.Count == 0 && !_serial.IsConnected)
        {
            _statusBar.SetState(false, "no COM ports found");
        }
    }

    private void RefreshAppTargets()
    {
        IReadOnlyList<string> activeApps;

        try
        {
            activeApps = _audioController.GetActiveAppNames();
        }
        catch
        {
            activeApps = [];
        }

        SafeUi(() =>
        {
            List<string> options = [AudioTargetOption.UnassignedDisplayName, AudioTargetOption.MasterDisplayName, .. activeApps];

            foreach (ChannelRow row in _rows)
            {
                row.SetOptions(options);
            }
        });
    }

    private void OnTargetSelected(int channelIndex, string displayText)
    {
        string key = AudioTargetOption.Normalize(displayText);

        if (key == _targetKeys[channelIndex])
        {
            return;
        }

        string previousKey = _targetKeys[channelIndex];

        if (_muted[channelIndex] && !string.IsNullOrEmpty(previousKey))
        {
            _audioController.SetMute(previousKey, false);
        }

        _targetKeys[channelIndex] = key;
        _muted[channelIndex] = false;
        _lastApplied[channelIndex] = -1;

        SetMappingTarget(channelIndex, key);
        _mapping.Save();

        _rows[channelIndex].SetTarget(key);
    }

    private void SetMappingTarget(int channelIndex, string key)
    {
        switch (channelIndex)
        {
            case 0:
                _mapping.Pot0Target = key;
                break;
            case 1:
                _mapping.Pot1Target = key;
                break;
            case 2:
                _mapping.Pot2Target = key;
                break;
        }
    }

    private void OnMuteToggled(int channelIndex, bool muted)
    {
        _muted[channelIndex] = muted;
        _audioController.SetMute(_targetKeys[channelIndex], muted);
    }

    private void RestoreLastKnownVolumes()
    {
        if (_mapping.LastPot0 is not int pot0 || _mapping.LastPot1 is not int pot1 || _mapping.LastPot2 is not int pot2)
        {
            return;
        }

        TryApplyPotVolume(pot0, 0);
        TryApplyPotVolume(pot1, 1);
        TryApplyPotVolume(pot2, 2);

        UpdateDisplayedVolume(pot0, 0);
        UpdateDisplayedVolume(pot1, 1);
        UpdateDisplayedVolume(pot2, 2);
    }

    private void RememberPotVolumes(PotSnapshot snapshot)
    {
        _mapping.LastPot0 = snapshot.Pot0;
        _mapping.LastPot1 = snapshot.Pot1;
        _mapping.LastPot2 = snapshot.Pot2;
    }

    private void ApplyPotVolumes(PotSnapshot snapshot)
    {
        TryApplyPotVolume(snapshot.Pot0, 0);
        TryApplyPotVolume(snapshot.Pot1, 1);
        TryApplyPotVolume(snapshot.Pot2, 2);
    }

    private void TryApplyPotVolume(int normalized, int channelIndex)
    {
        string targetKey = _targetKeys[channelIndex];

        if (string.IsNullOrEmpty(targetKey))
        {
            return;
        }

        int lastApplied = _lastApplied[channelIndex];

        if (lastApplied >= 0 && Math.Abs(normalized - lastApplied) < VolumeChangeThreshold)
        {
            return;
        }

        _lastApplied[channelIndex] = normalized;

        double volume = normalized / 1000.0;

        _audioController.ApplyVolume(targetKey, volume);
    }

    private void UpdateDisplayedVolume(int normalized, int channelIndex)
    {
        int lastDisplayed = _lastDisplayed[channelIndex];

        if (lastDisplayed >= 0 && Math.Abs(normalized - lastDisplayed) < DisplayChangeThreshold)
        {
            return;
        }

        _lastDisplayed[channelIndex] = normalized;
        _rows[channelIndex].SetVolume(normalized);
    }

    private void DisplaySnapshot(PotSnapshot snapshot)
    {
        UpdateDisplayedVolume(snapshot.Pot0, 0);
        UpdateDisplayedVolume(snapshot.Pot1, 1);
        UpdateDisplayedVolume(snapshot.Pot2, 2);
    }

    private void OnSerialStatusChanged(string message)
    {
        bool connected = _serial.IsConnected;

        _statusBar.SetState(connected, connected ? string.Empty : message);
        _drawer.SetConnected(connected);
    }

    private void AppendRawLine(string line)
    {
        TextBox log = _drawer.RawLogBox;

        if (log.Lines.Length > 120)
        {
            log.Clear();
        }

        log.AppendText(line + Environment.NewLine);
    }

    private void SafeUi(Action action)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }

    public void ShutDown()
    {
        _allowClose = true;
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_allowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        _appListRefreshTimer.Stop();
        _appListRefreshTimer.Dispose();

        _mapping.Save();

        _serial.Dispose();
        _audioController.Dispose();
        base.OnFormClosing(e);
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int attributeValue, int attributeSize);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _windowIcon.Dispose();
        }

        base.Dispose(disposing);
    }
}
