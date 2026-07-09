using VolumeManager.UI.Branding;
using VolumeManager.UI.Forms;

namespace VolumeManager.Application;

public sealed class TrayApplicationContext : ApplicationContext
{
    private readonly MainForm _mainForm;
    private readonly Icon _trayIconImage;
    private readonly NotifyIcon _trayIcon;
    private bool _trayIconDisposed;

    public TrayApplicationContext()
    {
        _mainForm = new MainForm();
        _trayIconImage = AppIcon.Create();

        var menu = new ContextMenuStrip();

        menu.Items.Add("Open", null, (_, _) => ShowMainForm());
        menu.Items.Add("Exit", null, (_, _) => ExitApplication());

        _trayIcon = new NotifyIcon
        {
            Text = "Volume Manager",
            Icon = _trayIconImage,
            Visible = true,
            ContextMenuStrip = menu
        };

        _trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowMainForm();
            }
        };

        ShowMainForm();
    }

    private void ShowMainForm()
    {
        _mainForm.Show();
        _mainForm.WindowState = FormWindowState.Normal;
        _mainForm.Activate();
    }

    private void ExitApplication()
    {
        DisposeTrayIcon();
        _mainForm.ShutDown();

        System.Windows.Forms.Application.Exit();
    }

    private void DisposeTrayIcon()
    {
        if (_trayIconDisposed)
        {
            return;
        }

        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        _trayIconImage.Dispose();
        _trayIconDisposed = true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeTrayIcon();
        }

        base.Dispose(disposing);
    }
}
