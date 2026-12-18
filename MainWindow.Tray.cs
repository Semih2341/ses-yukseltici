using System.ComponentModel;
using System.Windows;
using WinForms = System.Windows.Forms;

namespace SesYukseltici;

/// <summary>
/// Sistem tepsisi: kapat düğmesi programı kapatmaz, tepsiye küçültür.
/// Gerçekten çıkmak için tepsi menüsündeki "Çıkış" kullanılır.
/// </summary>
public partial class MainWindow
{
    private WinForms.NotifyIcon _tray = null!;
    private WinForms.ToolStripMenuItem _trayPowerItem = null!;
    private bool _exiting;
    private bool _trayHintShown;

    private void SetupTray()
    {
        var menu = new WinForms.ContextMenuStrip();
        var openItem = new WinForms.ToolStripMenuItem("Aç", null, (_, _) => ShowFromTray())
        {
            Font = new System.Drawing.Font(WinForms.Control.DefaultFont, System.Drawing.FontStyle.Bold),
        };
        _trayPowerItem = new WinForms.ToolStripMenuItem("", null, (_, _) => PowerSwitch.IsChecked = PowerSwitch.IsChecked != true);
        menu.Items.Add(openItem);
        menu.Items.Add(_trayPowerItem);
        menu.Items.Add(new WinForms.ToolStripSeparator());
        menu.Items.Add(new WinForms.ToolStripMenuItem("Çıkış", null, (_, _) => ExitApp()));

        _tray = new WinForms.NotifyIcon
        {
            Icon = LoadTrayIcon(),
            Text = "Ses Yükseltici",
            ContextMenuStrip = menu,
            Visible = true,
        };
        _tray.MouseClick += (_, e) => { if (e.Button == WinForms.MouseButtons.Left) ShowFromTray(); };

        Closing += OnWindowClosing;
        Closed += (_, _) => _tray.Dispose();
        // Windows kapanırken / oturum kapatılırken tepsiye küçültme, gerçekten kapan.
        System.Windows.Application.Current.SessionEnding += (_, _) => _exiting = true;
        UpdateTray();
    }

    private static System.Drawing.Icon LoadTrayIcon()
    {
        var info = System.Windows.Application.GetResourceStream(new Uri("pack://application:,,,/icon.ico"));
        using var stream = info.Stream;
        // Tepsi küçük ikon kullanır; doğru boyutu Windows'a göre seç.
        return new System.Drawing.Icon(stream, WinForms.SystemInformation.SmallIconSize);
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        if (_exiting) return;
        e.Cancel = true;
        Hide();
        if (!_trayHintShown)
        {
            _trayHintShown = true;
            _tray.ShowBalloonTip(3000, "Ses Yükseltici arka planda",
                "Ses ayarların çalışmaya devam ediyor. Açmak için tepsideki simgeye tıkla.", WinForms.ToolTipIcon.None);
        }
    }

    public void ShowFromTray()
    {
        Show();
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        // Başka pencerelerin arkasında kalmasın.
        Topmost = true;
        Topmost = false;
        Focus();
    }

    private void ExitApp()
    {
        _exiting = true;
        _tray.Visible = false;
        Close();
    }

    private void UpdateTray()
    {
        if (_tray == null) return;
        var preset = Presets.Find(_settings.PresetId);
        _tray.Text = _settings.Enabled
            ? $"Ses Yükseltici: {preset.Name}, +{_settings.BoostDb:0} dB"
            : "Ses Yükseltici: kapalı";
        _trayPowerItem.Text = _settings.Enabled ? "Ses yükseltmeyi kapat" : "Ses yükseltmeyi aç";
    }
}
