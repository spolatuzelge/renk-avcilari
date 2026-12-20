namespace RenkAvcilari;

/// <summary>
/// Kutu ızgarasını yönetir. Her sütun bir List&lt;Kutu&gt;'dur;
/// listenin 0. elemanı sütunun en alttaki (ön sıradaki) kutusudur.
/// </summary>
public class OyunAlani
{
    private readonly List<Kutu>[] sutunlar;
    private readonly Dictionary<Renk, int> kalanRenk;

    public int Satir { get; }
    public int ToplamKalan { get; private set; }
    public int SutunSayisi => sutunlar.Length;
    public IReadOnlyDictionary<Renk, int> KalanRenkler => kalanRenk;

    /// <summary>Kutuları rastgele dağıtarak yeni bir alan kurar.</summary>
    public OyunAlani(int sutunSayisi, int satir, IList<Renk> renkler, Random rnd)
    {
        Satir = satir;
        sutunlar = new List<Kutu>[sutunSayisi];
        kalanRenk = new Dictionary<Renk, int>();
        foreach (Renk r in renkler)
            kalanRenk[r] = 0;

        for (int s = 0; s < sutunSayisi; s++)
        {
            sutunlar[s] = new List<Kutu>();
            for (int i = 0; i < satir; i++)
            {
                Renk r = renkler[rnd.Next(renkler.Count)];
                sutunlar[s].Add(new Kutu(r));
                kalanRenk[r]++;
                ToplamKalan++;
            }
        }
    }

    // Kopya oluşturmak için (çözülebilirlik denemesinde kullanılır).
    private OyunAlani(List<Kutu>[] sutunlar, Dictionary<Renk, int> kalanRenk, int satir, int toplam)
    {
        this.sutunlar = sutunlar;
        this.kalanRenk = kalanRenk;
        Satir = satir;
        ToplamKalan = toplam;
    }

    /// <summary>Sütunun ön sıradaki kutusu; sütun boşsa null.</summary>
    public Kutu? OndekiKutu(int sutun) =>
        sutunlar[sutun].Count > 0 ? sutunlar[sutun][0] : null;

    /// <summary>Sütundaki sira. kutu (0 = en ön).</summary>
    public Kutu KutuAl(int sutun, int sira) => sutunlar[sutun][sira];

    public int SutunUzunluk(int sutun) => sutunlar[sutun].Count;

    /// <summary>Sütunun ön kutusunu siler; arkadaki kutular öne geçer.</summary>
    public void KutuSil(int sutun)
    {
        if (sutunlar[sutun].Count == 0)
            return;

        Kutu silinen = sutunlar[sutun][0];
        sutunlar[sutun].RemoveAt(0);
        kalanRenk[silinen.Renk]--;
        ToplamKalan--;
    }

    public int KalanSayi(Renk renk) =>
        kalanRenk.TryGetValue(renk, out int sayi) ? sayi : 0;

    public OyunAlani Kopya()
    {
        var yeniSutunlar = new List<Kutu>[sutunlar.Length];
        for (int s = 0; s < sutunlar.Length; s++)
            yeniSutunlar[s] = new List<Kutu>(sutunlar[s]);
        return new OyunAlani(yeniSutunlar, new Dictionary<Renk, int>(kalanRenk), Satir, ToplamKalan);
    }
}
