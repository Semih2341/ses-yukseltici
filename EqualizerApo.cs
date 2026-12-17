using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace SesYukseltici;

/// <summary>
/// Equalizer APO'nun ayar klasörünü bulur ve bizim profil dosyamızı yazar.
/// APO, ayar dosyası değişince sesi anında (yeniden başlatmadan) günceller.
/// </summary>
public static class EqualizerApo
{
    public const string ProfileFile = "SesYukseltici.txt";
    private const string BackupFile = "config.txt.yedek";
    private static readonly Encoding Utf8 = new UTF8Encoding(false);

    public static string? FindConfigDir()
    {
        foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
        {
            try
            {
                using var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
                using var key = root.OpenSubKey(@"SOFTWARE\EqualizerAPO");
                if (key?.GetValue("InstallPath") is string path)
                {
                    var dir = Path.Combine(path, "config");
                    if (Directory.Exists(dir)) return dir;
                }
            }
            catch { /* sonraki görünümü dene */ }
        }

        var fallback = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "EqualizerAPO", "config");
        return Directory.Exists(fallback) ? fallback : null;
    }

    public static void Apply(string configDir, Preset preset, double boostDb, bool enabled)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Ses Yükseltici tarafından otomatik oluşturuldu. Elle düzenleme, üzerine yazılır.");
        if (enabled)
        {
            sb.AppendLine($"# Mod: {preset.Name}");
            sb.AppendLine($"Preamp: {boostDb.ToString("0.#", CultureInfo.InvariantCulture)} dB");
            for (int i = 0; i < preset.Bands.Length; i++)
                sb.AppendLine($"Filter {i + 1}: {preset.Bands[i].ToConfig()}");
        }
        else
        {
            sb.AppendLine("# Kapalı: ses olduğu gibi geçer.");
        }

        WriteAtomic(Path.Combine(configDir, ProfileFile), sb.ToString());
        EnsureIncluded(configDir);
    }

    /// <summary>
    /// config.txt sadece bizim profilimizi çağıracak şekilde ayarlanır.
    /// Kullanıcının eski ayarları ilk seferde config.txt.yedek olarak saklanır.
    /// </summary>
    private static void EnsureIncluded(string configDir)
    {
        var config = Path.Combine(configDir, "config.txt");
        var include = $"Include: {ProfileFile}";
        var existing = File.Exists(config) ? File.ReadAllText(config) : "";
        if (existing.Contains(include, StringComparison.OrdinalIgnoreCase)) return;

        var backup = Path.Combine(configDir, BackupFile);
        if (existing.Length > 0 && !File.Exists(backup))
            File.Copy(config, backup);

        WriteAtomic(config,
            $"# Ses Yükseltici tarafından yönetiliyor. Eski ayarların: {BackupFile}\r\n{include}\r\n");
    }

    private static void WriteAtomic(string path, string content)
    {
        var temp = path + ".tmp";
        File.WriteAllText(temp, content, Utf8);
        File.Move(temp, path, overwrite: true);
    }
}
