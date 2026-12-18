using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace SesYukseltici;

public partial class MainWindow : Window
{
    private const double ClipWarningDb = 9;

    private readonly AppSettings _settings = AppSettings.Load();
    private readonly DispatcherTimer _applyTimer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    private string? _configDir;

    public MainWindow()
    {
        InitializeComponent();
        SetupTray();

        foreach (var preset in Presets.All)
        {
            var button = new RadioButton
            {
                Style = (Style)FindResource("ModeButton"),
                GroupName = "mode",
                Content = BuildCard(preset),
                IsChecked = preset.Id == _settings.PresetId,
            };
            button.Checked += (_, _) => { _settings.PresetId = preset.Id; ScheduleApply(); };
            ModeGrid.Children.Add(button);
        }

        BoostSlider.Value = _settings.BoostDb;
        PowerSwitch.IsChecked = _settings.Enabled;
        UpdatePowerLabel();

        BoostSlider.ValueChanged += (_, e) => { _settings.BoostDb = e.NewValue; UpdateBoostText(); ScheduleApply(); };
        PowerSwitch.Checked += (_, _) => OnPowerChanged(true);
        PowerSwitch.Unchecked += (_, _) => OnPowerChanged(false);
        DownloadApoButton.Click += (_, _) => OpenUrl("https://sourceforge.net/projects/equalizerapo/");
        RecheckButton.Click += (_, _) => { DetectApo(); Apply(); };
        _applyTimer.Tick += (_, _) => { _applyTimer.Stop(); Apply(); };

        UpdateBoostText();
        DetectApo();
        Apply();
    }

    private UIElement BuildCard(Preset preset)
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock { Text = preset.Icon, FontSize = 26, FontFamily = new FontFamily("Segoe UI Emoji") });
        panel.Children.Add(new TextBlock { Text = preset.Name, FontSize = 15, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 6, 0, 2) });
        panel.Children.Add(new TextBlock
        {
            Text = preset.Description, FontSize = 12, TextWrapping = TextWrapping.Wrap,
            Foreground = (Brush)FindResource("Muted"),
        });
        return panel;
    }

    private void OnPowerChanged(bool enabled)
    {
        _settings.Enabled = enabled;
        UpdatePowerLabel();
        Apply();
    }

    private void UpdatePowerLabel() => PowerSwitch.Content = PowerSwitch.IsChecked == true ? "Açık" : "Kapalı";

    private void UpdateBoostText()
    {
        BoostText.Text = $"+{_settings.BoostDb:0} dB";
        var peak = _settings.BoostDb + Presets.Find(_settings.PresetId).MaxBoostDb;
        ClipWarning.Visibility = peak > ClipWarningDb ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ScheduleApply()
    {
        UpdateBoostText();
        _applyTimer.Stop();
        _applyTimer.Start();
    }

    private void DetectApo()
    {
        _configDir = EqualizerApo.FindConfigDir();
        ApoMissingPanel.Visibility = _configDir == null ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Apply()
    {
        _settings.Save();
        UpdateTray();
        var preset = Presets.Find(_settings.PresetId);
        if (_configDir == null)
        {
            StatusText.Text = "Ses motoru kurulunca seçtiğin ayarlar otomatik uygulanacak.";
            return;
        }

        try
        {
            EqualizerApo.Apply(_configDir, preset, _settings.BoostDb, _settings.Enabled);
            StatusText.Text = _settings.Enabled
                ? $"✓ {preset.Name} modu açık, +{_settings.BoostDb:0} dB"
                : "Kapalı: ses orijinal haliyle çalıyor.";
        }
        catch (UnauthorizedAccessException)
        {
            StatusText.Text = "Ses motorunun ayar klasörüne yazılamadı. Programı yönetici olarak çalıştırmayı dene.";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Ayar uygulanamadı: " + ex.Message;
        }
    }

    private static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch { /* tarayıcı açılamadı */ }
    }
}
