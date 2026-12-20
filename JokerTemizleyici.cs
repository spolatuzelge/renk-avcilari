using System.Drawing.Drawing2D;

namespace RenkAvcilari;

/// <summary>Her renkten kutuyu temizleyebilir; kapasitesi düşüktür.</summary>
public class JokerTemizleyici : Temizleyici
{
    // Joker'in belirli bir rengi yoktur; taban sınıf için yer tutucu bir renk verilir
    // ve HedefMi/Ciz içinde kullanılmaz.
    public JokerTemizleyici(int kapasite) : base(Renk.Kirmizi, kapasite)
    {
    }

    public override string Tanim => "Joker temizleyici";

    public override string TurEtiketi => "JOKER";

    public override bool HedefMi(Kutu kutu) => true;

    /// <summary>En kalabalık sütunun ön kutusunu temizler.</summary>
    public override int Temizle(OyunAlani alan)
    {
        if (Kapasite <= 0)
            return 0;

        int sutun = HedefSutun(alan);
        if (sutun == -1)
            return 0;

        alan.KutuSil(sutun);
        KapasiteAzalt();
        return 1;
    }

    /// <summary>Joker en kalabalık sütunu hedef alır.</summary>
    public override int HedefSutun(OyunAlani alan)
    {
        int enIyiSutun = -1;
        for (int s = 0; s < alan.SutunSayisi; s++)
        {
            Kutu? kutu = alan.OndekiKutu(s);
            if (kutu == null || !HedefMi(kutu))
                continue;
            if (enIyiSutun == -1 || alan.SutunUzunluk(s) > alan.SutunUzunluk(enIyiSutun))
                enIyiSutun = s;
        }

        return enIyiSutun;
    }

    public override Temizleyici Kopyala() => new JokerTemizleyici(Kapasite);

    public override void Ciz(Graphics g, Rectangle alan)
    {
        using var yol = Cizim.YuvarlakYol(alan, Math.Max(3, alan.Height / 6));
        using var firca = new LinearGradientBrush(alan, Color.Red, Color.Purple, 45f);
        firca.InterpolationColors = new ColorBlend
        {
            Positions = new[] { 0f, 0.25f, 0.5f, 0.75f, 1f },
            Colors = new[]
            {
                Color.FromArgb(231, 76, 60),
                Color.FromArgb(241, 196, 15),
                Color.FromArgb(39, 174, 96),
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(155, 89, 182)
            }
        };
        using var kalem = new Pen(Color.White, 2f);
        g.FillPath(firca, yol);
        g.DrawPath(kalem, yol);
        YazilariCiz(g, alan, Color.White);
    }
}
