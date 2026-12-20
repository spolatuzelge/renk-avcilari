using System.Drawing.Drawing2D;

namespace RenkAvcilari;

/// <summary>
/// Tüm temizleyicilerin soyut atası. Renk ve kapasite gibi ortak durumu tutar;
/// hangi kutuyu ve nasıl temizleyeceğine alt sınıflar karar verir.
/// </summary>
public abstract class Temizleyici : ITemizleyebilir, ICizilebilir
{
    protected Temizleyici(Renk renk, int kapasite)
    {
        Renk = renk;
        Kapasite = kapasite;
    }

    public Renk Renk { get; }

    /// <summary>Kalan kapasite. Dışarıdan değiştirilemez.</summary>
    public int Kapasite { get; private set; }

    /// <summary>Ekranda ve durum çubuğunda görünen ad.</summary>
    public abstract string Tanim { get; }

    /// <summary>Kutu üzerinde yazan tür etiketi (NORMAL, JOKER, BOMBA).</summary>
    public abstract string TurEtiketi { get; }

    public abstract bool HedefMi(Kutu kutu);

    public abstract int Temizle(OyunAlani alan);

    public abstract void Ciz(Graphics g, Rectangle alan);

    /// <summary>Aynı türden ve aynı durumda yeni bir temizleyici üretir.</summary>
    public abstract Temizleyici Kopyala();

    /// <summary>Kapasiteyi bir azaltır. Yalnızca temizleyicinin kendisi çağırabilir.</summary>
    protected void KapasiteAzalt()
    {
        if (Kapasite > 0)
            Kapasite--;
    }

    /// <summary>Ön sırada temizleyebileceği en az bir kutu var mı?</summary>
    public bool HamleYapabilirMi(OyunAlani alan)
    {
        if (Kapasite <= 0)
            return false;

        for (int s = 0; s < alan.SutunSayisi; s++)
        {
            Kutu? kutu = alan.OndekiKutu(s);
            if (kutu != null && HedefMi(kutu))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Sıradaki adımda gidilecek sütun; hedef yoksa -1.
    /// Varsayılan: soldan sağa ilk uygun sütun.
    /// </summary>
    public virtual int HedefSutun(OyunAlani alan)
    {
        for (int s = 0; s < alan.SutunSayisi; s++)
        {
            Kutu? kutu = alan.OndekiKutu(s);
            if (kutu != null && HedefMi(kutu))
                return s;
        }
        return -1;
    }

    /// <summary>Alanda bu temizleyicinin işi hâlâ var mı? Yoksa kendiliğinden ayrılır.</summary>
    public virtual bool IsiVarMi(OyunAlani alan) => alan.ToplamKalan > 0;

    /// <summary>Kapasite sayısını ve tür etiketini çizer.</summary>
    protected void YazilariCiz(Graphics g, Rectangle alan, Color yaziRengi)
    {
        using var sayiFont = new Font("Segoe UI", alan.Height * 0.46f, FontStyle.Bold, GraphicsUnit.Pixel);
        var sayiAlani = new RectangleF(alan.X, alan.Y, alan.Width, alan.Height * 0.78f);
        Cizim.GolgeliOrtala(g, Kapasite.ToString(), sayiFont, yaziRengi, sayiAlani);

        if (alan.Height >= 60)
        {
            using var etiketFont = new Font("Segoe UI", alan.Height * 0.105f, FontStyle.Bold, GraphicsUnit.Pixel);
            var etiketAlani = new RectangleF(alan.X, alan.Y + alan.Height * 0.74f, alan.Width, alan.Height * 0.22f);
            Cizim.GolgeliOrtala(g, TurEtiketi, etiketFont, yaziRengi, etiketAlani);
        }
    }
}
