using System.Drawing.Drawing2D;

namespace RenkAvcilari;

/// <summary>Izgaradaki tek bir renkli kutu. Rengi sonradan değişmez.</summary>
public class Kutu : ICizilebilir
{
    private readonly Renk renk;

    public Kutu(Renk renk)
    {
        this.renk = renk;
    }

    public Renk Renk => renk;

    public void Ciz(Graphics g, Rectangle alan)
    {
        Color ana = RenkYardimci.Getir(renk);
        using var yol = Cizim.YuvarlakYol(alan, Math.Max(3, alan.Height / 6));
        using var firca = new LinearGradientBrush(alan, ControlPaint.Light(ana, 0.35f), ana, 90f);
        using var kalem = new Pen(ControlPaint.Dark(ana, 0.15f), 1.5f);
        g.FillPath(firca, yol);
        g.DrawPath(kalem, yol);
    }
}
