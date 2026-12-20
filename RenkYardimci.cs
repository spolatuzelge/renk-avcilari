using System.Drawing.Drawing2D;

namespace RenkAvcilari;

/// <summary>Renk enum'unu ekran renklerine ve Türkçe adlara çevirir.</summary>
public static class RenkYardimci
{
    public static Color Getir(Renk renk) => renk switch
    {
        Renk.Kirmizi => Color.FromArgb(231, 76, 60),
        Renk.Mavi => Color.FromArgb(52, 152, 219),
        Renk.Yesil => Color.FromArgb(39, 174, 96),
        Renk.Sari => Color.FromArgb(241, 196, 15),
        Renk.Mor => Color.FromArgb(155, 89, 182),
        _ => Color.Gray
    };

    /// <summary>Renk üzerine yazılacak yazının okunur rengi.</summary>
    public static Color YaziRengi(Renk renk) =>
        renk == Renk.Sari ? Color.FromArgb(40, 40, 40) : Color.White;

    public static string Ad(Renk renk) => renk switch
    {
        Renk.Kirmizi => "Kırmızı",
        Renk.Mavi => "Mavi",
        Renk.Yesil => "Yeşil",
        Renk.Sari => "Sarı",
        Renk.Mor => "Mor",
        _ => renk.ToString()
    };
}

/// <summary>Çizim için küçük yardımcı metotlar.</summary>
public static class Cizim
{
    public static GraphicsPath YuvarlakYol(Rectangle r, int yaricap)
    {
        int d = Math.Max(2, yaricap * 2);
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, d, d, 180, 90);
        yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    public static void Ortala(Graphics g, string metin, Font font, Brush firca, RectangleF alan)
    {
        using var bicim = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        g.DrawString(metin, font, firca, alan, bicim);
    }

    public static void GolgeliOrtala(Graphics g, string metin, Font font, Color renk, RectangleF alan)
    {
        using var golge = new SolidBrush(Color.FromArgb(90, 0, 0, 0));
        using var firca = new SolidBrush(renk);
        Ortala(g, metin, font, golge, new RectangleF(alan.X + 1, alan.Y + 1, alan.Width, alan.Height));
        Ortala(g, metin, font, firca, alan);
    }
}
