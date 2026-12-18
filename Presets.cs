using System.Globalization;

namespace SesYukseltici;

public enum FilterType { Peak, LowShelf, HighShelf }

public sealed record EqBand(FilterType Type, double Freq, double GainDb, double Q = 1.0)
{
    /// <summary>Equalizer APO "Filter:" satırının gövdesi. Ondalık ayırıcı her zaman nokta olmalı.</summary>
    public string ToConfig() => Type switch
    {
        FilterType.Peak => $"ON PK Fc {F(Freq)} Hz Gain {F(GainDb)} dB Q {F(Q)}",
        FilterType.LowShelf => $"ON LSC Fc {F(Freq)} Hz Gain {F(GainDb)} dB Q {F(Q)}",
        FilterType.HighShelf => $"ON HSC Fc {F(Freq)} Hz Gain {F(GainDb)} dB Q {F(Q)}",
        _ => throw new ArgumentOutOfRangeException(),
    };

    private static string F(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
}

public sealed record Preset(string Id, string Icon, string Name, string Description, EqBand[] Bands)
{
    /// <summary>EQ'nun en fazla kaç dB yükselttiği (cızırtı uyarısı için).</summary>
    public double MaxBoostDb => Bands.Length == 0 ? 0 : Math.Max(0, Bands.Max(b => b.GainDb));
}

public static class Presets
{
    public static readonly Preset[] All =
    {
        new("valo", "🎯", "Valo", "Ayak sesi ve yetenek sesleri öne çıkar, patlama bası kısılır.", new EqBand[]
        {
            new(FilterType.LowShelf, 100, -3, 0.7),
            new(FilterType.Peak, 250, -2, 1.0),
            new(FilterType.Peak, 2000, 3, 1.2),
            new(FilterType.Peak, 4000, 4, 1.0),
            new(FilterType.HighShelf, 8000, 1.5, 0.7),
        }),
        new("warzone", "💣", "Warzone", "Uzak ayak sesi ve araçlar belirgin, silah sesi kulak patlatmaz.", new EqBand[]
        {
            new(FilterType.LowShelf, 120, -4, 0.7),
            new(FilterType.Peak, 500, -1.5, 1.0),
            new(FilterType.Peak, 1500, 3, 1.0),
            new(FilterType.Peak, 3500, 4, 1.0),
            new(FilterType.HighShelf, 9000, 1, 0.7),
        }),
        new("gta", "🚗", "GTA 5", "Dolgun bas, motor sesi ve araç radyosu ön planda.", new EqBand[]
        {
            new(FilterType.LowShelf, 90, 4, 0.7),
            new(FilterType.Peak, 300, -1, 1.0),
            new(FilterType.Peak, 3000, 2, 1.0),
            new(FilterType.HighShelf, 10000, 2, 0.7),
        }),
        new("radyo", "📻", "Radyo / Müzik", "Sıcak, dolgun ve canlı ses.", new EqBand[]
        {
            new(FilterType.LowShelf, 80, 4, 0.7),
            new(FilterType.Peak, 250, 1, 1.0),
            new(FilterType.Peak, 2500, -1, 1.0),
            new(FilterType.HighShelf, 10000, 3, 0.7),
        }),
        new("sinema", "🎬", "Sinema", "Diyaloglar net, efektler dengeli.", new EqBand[]
        {
            new(FilterType.LowShelf, 60, 2, 0.7),
            new(FilterType.Peak, 300, -2, 1.0),
            new(FilterType.Peak, 2500, 3, 0.8),
            new(FilterType.HighShelf, 10000, 1, 0.7),
        }),
        new("duz", "🔊", "Sadece Yükselt", "Ses karakterine dokunmaz, sadece güçlendirir.", Array.Empty<EqBand>()),
    };

    public static Preset Find(string id) => All.FirstOrDefault(p => p.Id == id) ?? All[0];
}
