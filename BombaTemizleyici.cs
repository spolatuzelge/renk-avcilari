using System.Drawing.Drawing2D;

namespace RenkAvcilari;

/// <summary>Tek kullanımlıktır; ön sıradaki tüm kutuları renk fark etmeksizin bir seferde temizler.</summary>
public class BombaTemizleyici : Temizleyici
{
    // Bombanın rengi yoktur; taban sınıf için yer tutucu bir renk verilir.
    public BombaTemizleyici() : base(Renk.Kirmizi, 1)
    {
    }

    public override string Tanim => "Bomba";

    public override string TurEtiketi => "BOMBA";

    public override bool HedefMi(Kutu kutu) => true;

    /// <summary>Ön sıradaki bütün kutuları siler ve kapasitesini tüketir.</summary>
    public override int Temizle(OyunAlani alan)
    {
        if (Kapasite <= 0)
            return 0;

        int temizlenen = 0;
        for (int s = 0; s < alan.SutunSayisi; s++)
        {
            if (alan.OndekiKutu(s) != null)
            {
                alan.KutuSil(s);
                temizlenen++;
            }
        }

        KapasiteAzalt();
        return temizlenen;
    }

    /// <summary>Bomba tüm ön sırayı temizlediği için ortaya gider.</summary>
    public override int HedefSutun(OyunAlani alan) => alan.ToplamKalan > 0 ? alan.SutunSayisi / 2 : -1;

    public override Temizleyici Kopyala() => new BombaTemizleyici();

    public override void Ciz(Graphics g, Rectangle alan)
    {
        using var yol = Cizim.YuvarlakYol(alan, Math.Max(3, alan.Height / 6));
        using var firca = new LinearGradientBrush(alan, Color.FromArgb(70, 70, 78), Color.FromArgb(25, 25, 30), 90f);
        using var kalem = new Pen(Color.FromArgb(231, 76, 60), 3f);
        g.FillPath(firca, yol);
        g.DrawPath(kalem, yol);
        YazilariCiz(g, alan, Color.FromArgb(255, 120, 90));
    }
}
