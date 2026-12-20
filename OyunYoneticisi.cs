namespace RenkAvcilari;

public enum OyunDurumu
{
    Devam,
    Kazandi,
    Kaybetti
}

/// <summary>
/// Oyunun kurallarını yönetir: temizleyicileri üretir, hamleleri uygular,
/// skoru, süreyi ve kazanma/kaybetme durumunu takip eder.
/// </summary>
public class OyunYoneticisi
{
    public const int GorunenSayisi = 5;
    private const int KutuPuani = 10;
    private const int SureBonusu = 10;

    private readonly Random rnd;
    private readonly List<Temizleyici> aktif;
    private readonly Queue<Temizleyici> bekleyen;
    private Temizleyici? secili;

    public OyunYoneticisi(Seviye seviye)
    {
        rnd = new Random();
        aktif = new List<Temizleyici>();
        secili = null;
        Seviye = seviye;
        KalanSure = seviye.Sure;
        Skor = 0;
        Hamle = 0;
        BonusPuan = 0;
        SonHamleTemizlenen = 0;
        Durum = OyunDurumu.Devam;

        List<Renk> renkler = Enum.GetValues<Renk>().Take(seviye.RenkSayisi).ToList();

        // Rastgele bir tahta ve temizleyici dizilimi üret; temel bir
        // stratejiyle çözülebilen ilk dizilimi kullan.
        OyunAlani alan;
        List<Temizleyici> liste;
        int deneme = 0;
        do
        {
            alan = new OyunAlani(seviye.Sutun, seviye.Satir, renkler, rnd);
            liste = TemizleyiciUret(seviye, alan);
            deneme++;
        }
        while (!Cozulebilir(alan, liste) && deneme < 300);

        Alan = alan;
        BaslangicRenk = new Dictionary<Renk, int>(alan.KalanRenkler);
        bekleyen = new Queue<Temizleyici>(liste);
        Guncelle(aktif, bekleyen, Alan);
    }

    public Seviye Seviye { get; }
    public OyunAlani Alan { get; }
    public IReadOnlyDictionary<Renk, int> BaslangicRenk { get; }
    public int Skor { get; private set; }
    public int Hamle { get; private set; }
    public int KalanSure { get; private set; }
    public int BonusPuan { get; private set; }
    public int SonHamleTemizlenen { get; private set; }
    public OyunDurumu Durum { get; private set; }

    public IReadOnlyList<Temizleyici> Aktif => aktif;
    public IEnumerable<Temizleyici> Bekleyen => bekleyen;
    public int BekleyenSayisi => bekleyen.Count;
    public Temizleyici? Secili => secili;
    public bool Calisiyor => secili != null;

    public bool KazandiMi() => Durum == OyunDurumu.Kazandi;
    public bool KaybettiMi() => Durum == OyunDurumu.Kaybetti;

    /// <summary>Oyuncu bir temizleyici seçer. Hamle yapılabiliyorsa true döner.</summary>
    public bool Sec(Temizleyici temizleyici)
    {
        if (Durum != OyunDurumu.Devam || secili != null || !aktif.Contains(temizleyici))
            return false;
        if (!temizleyici.HamleYapabilirMi(Alan))
            return false;

        secili = temizleyici;
        Hamle++;
        SonHamleTemizlenen = 0;
        return true;
    }

    /// <summary>Seçili temizleyicinin tek adımını işletir (Timer her tikte çağırır).</summary>
    public int Adim()
    {
        if (secili == null)
            return 0;

        int temizlenen = secili.Temizle(Alan);
        Skor += temizlenen * KutuPuani;
        SonHamleTemizlenen += temizlenen;

        if (temizlenen == 0 || secili.Kapasite <= 0 || Alan.ToplamKalan == 0)
        {
            secili = null;
            Guncelle(aktif, bekleyen, Alan);
            DurumuGuncelle();
        }
        return temizlenen;
    }

    /// <summary>Süreyi bir saniye azaltır.</summary>
    public void SaniyeGecti()
    {
        if (Durum != OyunDurumu.Devam)
            return;

        if (KalanSure > 0)
            KalanSure--;
        DurumuGuncelle();
    }

    public string Rutbe()
    {
        if (Durum != OyunDurumu.Kazandi)
            return "Acemi";

        double enYuksek = Seviye.Sure * SureBonusu + Seviye.Sutun * Seviye.Satir * KutuPuani;
        double oran = Skor / enYuksek;
        if (oran >= 0.7) return "Renk Ustası";
        if (oran >= 0.45) return "Renk Avcısı";
        return "Çaylak";
    }

    private void DurumuGuncelle()
    {
        if (Durum != OyunDurumu.Devam)
            return;

        if (Alan.ToplamKalan == 0)
        {
            Durum = OyunDurumu.Kazandi;
            BonusPuan = KalanSure * SureBonusu;
            Skor += BonusPuan;
            secili = null;
        }
        else if (KalanSure <= 0)
        {
            Durum = OyunDurumu.Kaybetti;
            secili = null;
        }
        else if (secili == null && !HamleKaldiMi())
        {
            Durum = OyunDurumu.Kaybetti;
        }
    }

    /// <summary>Görünen temizleyicilerden en az biri hamle yapabiliyor mu? (polimorfik döngü)</summary>
    private bool HamleKaldiMi()
    {
        foreach (Temizleyici t in aktif)
        {
            if (t.HamleYapabilirMi(Alan))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Biten ya da işi kalmayan temizleyicileri çıkarır, yerlerine kuyruktan yenilerini koyar
    /// ve görünen sayısını 5'e tamamlar.
    /// </summary>
    private static void Guncelle(List<Temizleyici> aktif, Queue<Temizleyici> kuyruk, OyunAlani alan)
    {
        int i = 0;
        while (i < aktif.Count)
        {
            Temizleyici t = aktif[i];
            if (t.Kapasite > 0 && t.IsiVarMi(alan))
            {
                i++;
                continue;
            }

            Temizleyici? yeni = SiradakiniAl(kuyruk, alan);
            if (yeni != null)
                aktif[i] = yeni;
            else
                aktif.RemoveAt(i);
        }

        while (aktif.Count < GorunenSayisi)
        {
            Temizleyici? yeni = SiradakiniAl(kuyruk, alan);
            if (yeni == null)
                break;
            aktif.Add(yeni);
        }
    }

    private static Temizleyici? SiradakiniAl(Queue<Temizleyici> kuyruk, OyunAlani alan)
    {
        while (kuyruk.Count > 0)
        {
            Temizleyici aday = kuyruk.Dequeue();
            if (aday.IsiVarMi(alan))
                return aday;
        }
        return null;
    }

    /// <summary>
    /// Her renk için temizleyicilerin toplam kapasitesi o renkteki kutu sayısına eşit olur.
    /// Ek olarak Joker ve Bomba temizleyiciler eklenir; liste karıştırılır.
    /// </summary>
    private List<Temizleyici> TemizleyiciUret(Seviye seviye, OyunAlani alan)
    {
        var liste = new List<Temizleyici>();

        foreach (Renk renk in Enum.GetValues<Renk>())
        {
            int kalan = alan.KalanSayi(renk);
            while (kalan > 0)
            {
                int kapasite = rnd.Next(3, 7);
                if (kapasite > kalan)
                    kapasite = kalan;
                else if (kalan - kapasite == 1)
                    kapasite++;

                liste.Add(new NormalTemizleyici(renk, kapasite));
                kalan -= kapasite;
            }
        }

        for (int j = 0; j < seviye.JokerSayisi; j++)
            liste.Add(new JokerTemizleyici(rnd.Next(2, 4)));
        for (int b = 0; b < seviye.BombaSayisi; b++)
            liste.Add(new BombaTemizleyici());

        for (int i = liste.Count - 1; i > 0; i--)
        {
            int k = rnd.Next(i + 1);
            (liste[i], liste[k]) = (liste[k], liste[i]);
        }
        return liste;
    }

    /// <summary>Basit bir stratejiyle (önce normal temizleyiciler) oyunun bitirilebildiğini doğrular.</summary>
    private static bool Cozulebilir(OyunAlani orijinal, List<Temizleyici> liste)
    {
        OyunAlani alan = orijinal.Kopya();
        var kuyruk = new Queue<Temizleyici>(liste.Select(t => t.Kopyala()));
        var gorunen = new List<Temizleyici>();
        Guncelle(gorunen, kuyruk, alan);

        int koruma = 0;
        while (alan.ToplamKalan > 0 && koruma++ < 1000)
        {
            Temizleyici? secim = gorunen.FirstOrDefault(t => t is NormalTemizleyici && t.HamleYapabilirMi(alan))
                                 ?? gorunen.FirstOrDefault(t => t.HamleYapabilirMi(alan));
            if (secim == null)
                return false;

            while (secim.Kapasite > 0 && secim.Temizle(alan) > 0)
            {
            }
            Guncelle(gorunen, kuyruk, alan);
        }
        return alan.ToplamKalan == 0;
    }
}
