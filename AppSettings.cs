using System.IO;
using System.Text.Json;

namespace SesYukseltici;

public sealed class AppSettings
{
    public string PresetId { get; set; } = "valo";
    public double BoostDb { get; set; } = 6;
    public bool Enabled { get; set; } = true;

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SesYukseltici", "ayarlar.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch { /* bozuk dosya: varsayılanlarla devam */ }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
        }
        catch { /* ayar kaydedilemese de program çalışmaya devam eder */ }
    }
}
