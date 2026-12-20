namespace RenkAvcilari;

/// <summary>Bir seviyenin ayarları: ızgara boyutu, renk sayısı, süre ve özel temizleyici sayıları.</summary>
public class Seviye
{
    public Seviye(string ad, string kisaAd, int sutun, int satir, int renkSayisi, int sure, int jokerSayisi, int bombaSayisi)
    {
        Ad = ad;
        KisaAd = kisaAd;
        Sutun = sutun;
        Satir = satir;
        RenkSayisi = renkSayisi;
        Sure = sure;
        JokerSayisi = jokerSayisi;
        BombaSayisi = bombaSayisi;
    }

    public string Ad { get; }
    public string KisaAd { get; }
    public int Sutun { get; }
    public int Satir { get; }
    public int RenkSayisi { get; }
    public int Sure { get; }
    public int JokerSayisi { get; }
    public int BombaSayisi { get; }

    /// <summary>Oyundaki seviyeler (salt okunur).</summary>
    public static IReadOnlyList<Seviye> Hepsi { get; } = new List<Seviye>
    {
        new Seviye("Seviye 1 (Kolay)", "Kolay", 5, 5, 4, 90, 2, 1),
        new Seviye("Seviye 2 (Orta)", "Orta", 7, 6, 5, 120, 2, 1),
        new Seviye("Seviye 3 (Zor)", "Zor", 8, 7, 5, 120, 1, 1)
    }.AsReadOnly();

    public override string ToString() => Ad;
}
