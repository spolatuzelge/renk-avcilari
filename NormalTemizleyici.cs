using System.Drawing.Drawing2D;

namespace RenkAvcilari;

/// <summary>Yalnızca kendi rengindeki kutuları temizler.</summary>
public class NormalTemizleyici : Temizleyici
{
    public NormalTemizleyici(Renk renk, int kapasite) : base(renk, kapasite)
    {
    }

    public override string Tanim => RenkYardimci.Ad(Renk) + " temizleyici";

    public override string TurEtiketi => "NORMAL";

    public override bool HedefMi(Kutu kutu) => kutu.Renk == Renk;

    /// <summary>Soldan sağa ilk uygun ön kutuyu temizler.</summary>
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

    /// <summary>Kendi renginden hiç kutu kalmadıysa işi bitmiştir.</summary>
    public override bool IsiVarMi(OyunAlani alan) => alan.KalanSayi(Renk) > 0;

    public override Temizleyici Kopyala() => new NormalTemizleyici(Renk, Kapasite);

    public override void Ciz(Graphics g, Rectangle alan)
    {
        Color ana = RenkYardimci.Getir(Renk);
        using var yol = Cizim.YuvarlakYol(alan, Math.Max(3, alan.Height / 6));
        using var firca = new LinearGradientBrush(alan, ControlPaint.Light(ana, 0.3f), ana, 90f);
        using var kalem = new Pen(ControlPaint.Dark(ana, 0.2f), 2f);
        g.FillPath(firca, yol);
        g.DrawPath(kalem, yol);
        YazilariCiz(g, alan, RenkYardimci.YaziRengi(Renk));
    }
}
