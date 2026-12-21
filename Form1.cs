using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace RenkAvcilari;

public partial class Form1 : Form
{
    // Renk paleti
    private static readonly Color Zemin = Color.FromArgb(24, 31, 42);
    private static readonly Color Kart = Color.FromArgb(34, 44, 60);
    private static readonly Color Kenar = Color.FromArgb(55, 68, 90);
    private static readonly Color Soluk = Color.FromArgb(150, 163, 184);

    // Yazı tipleri
    // Yazı tipleri piksel biriminde: düzen sabit pikselle çizildiği için ekran ölçeği (%125 vb.)
    // değişse bile yazılar yerinden taşmaz.
    private static Font Yazi(string ad, float punto, FontStyle stil = FontStyle.Regular) =>
        new Font(ad, punto * 96f / 72f, stil, GraphicsUnit.Pixel);

    private readonly Font fBaslik = Yazi("Segoe UI", 8.5f, FontStyle.Bold);
    private readonly Font fMetin = Yazi("Segoe UI", 9.5f);
    private readonly Font fDeger = Yazi("Segoe UI", 11f, FontStyle.Bold);
    private readonly Font fSure = Yazi("Consolas", 30f, FontStyle.Bold);

    private readonly System.Windows.Forms.Timer sureTimer = new System.Windows.Forms.Timer { Interval = 1000 };
    private readonly System.Windows.Forms.Timer animTimer = new System.Windows.Forms.Timer { Interval = 20 };
    private readonly List<Panel> paneller = new List<Panel>();
    private readonly ComboBox cmbSeviye = new ComboBox();
    private readonly Button btnYeni = new Button();

    private OyunYoneticisi yonetici = null!;
    private Panel tahta = null!;
    private Panel temizleyiciPanel = null!;
    private string durumMesaji = "";
    private string aktifTanim = "";
    private bool sonucGosterildi;
    private List<(int Skor, string Seviye)> yuksekSkorlar = new List<(int, string)>();

    // Yukarı giden temizleyici (animasyon)
    private const int UcanBoyut = 70;
    private const int BeklemeTiki = 12; // iki kutu arasındaki bekleme (x 20 ms)
    private readonly CizimPaneli ucan = new CizimPaneli();
    private Temizleyici? ucanTemizleyici;
    private PointF ucanKonum;
    private Point ucanHedef;
    private int bekleme;
    private bool donuyor;

    // Temizleyici yuvalarının yerleşimi
    private const int YuvaBoyut = 100;
    private const int YuvaAralik = 12;

    public Form1()
    {
        InitializeComponent();
        ArayuzuKur();
        YeniOyun();
    }

    // ------------------------------------------------------------ Arayüz kurulumu

    private void ArayuzuKur()
    {
        Text = "Renk Avcıları";
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(1000, 740);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Zemin;
        KeyPreview = true;
        DoubleBuffered = true;

        var baslik = new Label
        {
            Text = "Renk Avcıları",
            Font = Yazi("Segoe UI", 20f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(18, 10)
        };
        Controls.Add(baslik);

        var seviyeEtiket = new Label
        {
            Text = "Seviye:",
            ForeColor = Soluk,
            Font = fMetin,
            AutoSize = true,
            Location = new Point(660, 20)
        };
        Controls.Add(seviyeEtiket);

        cmbSeviye.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSeviye.Font = fMetin;
        cmbSeviye.Location = new Point(720, 16);
        cmbSeviye.Size = new Size(160, 28);
        foreach (Seviye s in Seviye.Hepsi)
            cmbSeviye.Items.Add(s);
        cmbSeviye.SelectedIndex = 1;
        cmbSeviye.SelectedIndexChanged += (_, _) => YeniOyun();
        Controls.Add(cmbSeviye);

        btnYeni.Text = "Yeni Oyun";
        btnYeni.Font = Yazi("Segoe UI", 9.5f, FontStyle.Bold);
        btnYeni.FlatStyle = FlatStyle.Flat;
        btnYeni.FlatAppearance.BorderSize = 0;
        btnYeni.BackColor = Color.FromArgb(52, 120, 220);
        btnYeni.ForeColor = Color.White;
        btnYeni.Location = new Point(895, 14);
        btnYeni.Size = new Size(90, 32);
        btnYeni.Cursor = Cursors.Hand;
        btnYeni.Click += (_, _) => YeniOyun();
        Controls.Add(btnYeni);

        // Sol sütun
        PanelOlustur(15, 65, 195, 180, SolCiz);
        PanelOlustur(15, 255, 195, 100, SureCiz);
        PanelOlustur(15, 365, 195, 115, TurCiz);
        PanelOlustur(15, 490, 195, 205, NasilCiz);

        // Orta
        tahta = PanelOlustur(225, 65, 560, 470, TahtaCiz);
        temizleyiciPanel = PanelOlustur(225, 545, 560, 150, TemizleyiciCiz);
        temizleyiciPanel.Cursor = Cursors.Hand;
        temizleyiciPanel.MouseClick += TemizleyiciTiklandi;

        // Sağ sütun
        PanelOlustur(795, 65, 190, 215, KalanRenkCiz);
        PanelOlustur(795, 290, 190, 205, SkorCiz);

        var durumCubugu = new Panel
        {
            Location = new Point(0, 705),
            Size = new Size(1000, 35),
            BackColor = Color.FromArgb(18, 24, 33)
        };
        durumCubugu.Paint += (_, e) =>
        {
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using var sol = new SolidBrush(Color.White);
            using var sag = new SolidBrush(Soluk);
            e.Graphics.DrawString(durumMesaji, fMetin, sol, 15, 8);
            using var bicim = new StringFormat { Alignment = StringAlignment.Far };
            e.Graphics.DrawString("1-5: temizleyici seç   N: yeni oyun", fMetin, sag,
                new RectangleF(0, 8, 985, 25), bicim);
        };
        Controls.Add(durumCubugu);
        paneller.Add(durumCubugu);

        ucan.Size = new Size(UcanBoyut, UcanBoyut);
        ucan.Visible = false;
        using (var yol = Cizim.YuvarlakYol(new Rectangle(0, 0, UcanBoyut, UcanBoyut), 12))
            ucan.Region = new Region(yol);
        ucan.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
            ucanTemizleyici?.Ciz(e.Graphics, new Rectangle(1, 1, UcanBoyut - 3, UcanBoyut - 3));
        };
        Controls.Add(ucan);

        sureTimer.Tick += SureTick;
        animTimer.Tick += AnimTick;
        KeyDown += TusaBasildi;
    }

    private Panel PanelOlustur(int x, int y, int w, int h, Action<Graphics, Control> cizici)
    {
        var panel = new CizimPaneli
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = Zemin
        };
        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            cizici(e.Graphics, panel);
        };
        Controls.Add(panel);
        paneller.Add(panel);
        return panel;
    }

    private void Yenile()
    {
        foreach (Panel p in paneller)
            p.Invalidate();
        ucan.Invalidate();
    }

    // ------------------------------------------------------------ Oyun akışı

    private void YeniOyun()
    {
        sureTimer.Stop();
        UcaniKaldir();
        sonucGosterildi = false;

        Seviye seviye = Seviye.Hepsi[cmbSeviye.SelectedIndex];
        yonetici = new OyunYoneticisi(seviye);
        yuksekSkorlar = SkorDeposu.EnYuksekler(5);
        durumMesaji = "Bir temizleyici seç.";

        Yenile();
        sureTimer.Start();
        ActiveControl = null;
    }

    private void TemizleyiciSec(int sira)
    {
        if (yonetici.Durum != OyunDurumu.Devam || yonetici.Calisiyor || ucanTemizleyici != null)
            return;
        if (sira < 0 || sira >= yonetici.Aktif.Count)
            return;

        Temizleyici t = yonetici.Aktif[sira];
        if (!yonetici.Sec(t))
        {
            durumMesaji = "Bu temizleyici şu an ön sırada hedef bulamıyor, başka birini seç.";
            Yenile();
            return;
        }

        aktifTanim = t.Tanim;
        durumMesaji = $"{aktifTanim} temizliyor...";
        Havalandir(t, sira);
        Yenile();
    }

    private void TemizleyiciTiklandi(object? sender, MouseEventArgs e)
    {
        for (int i = 0; i < yonetici.Aktif.Count; i++)
        {
            if (YuvaDikdortgeni(i).Contains(e.Location))
            {
                TemizleyiciSec(i);
                return;
            }
        }
    }

    private void TusaBasildi(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D5)
        {
            TemizleyiciSec(e.KeyCode - Keys.D1);
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.N)
        {
            YeniOyun();
            e.Handled = true;
        }
    }

    private void SureTick(object? sender, EventArgs e)
    {
        yonetici.SaniyeGecti();
        Yenile();
        SonucKontrol();
    }

    /// <summary>Seçilen temizleyiciyi yuvasından kaldırıp hedef sütuna doğru gönderir.</summary>
    private void Havalandir(Temizleyici t, int sira)
    {
        ucanTemizleyici = t;
        donuyor = false;
        bekleme = BeklemeTiki;

        Rectangle yuva = YuvaDikdortgeni(sira);
        int fark = (YuvaBoyut - UcanBoyut) / 2;
        ucanKonum = new PointF(temizleyiciPanel.Left + yuva.X + fark, temizleyiciPanel.Top + yuva.Y + fark);
        ucanHedef = SutunAltiKonumu(t.HedefSutun(yonetici.Alan));

        ucan.Location = Point.Round(ucanKonum);
        ucan.Visible = true;
        ucan.BringToFront();
        animTimer.Start();
    }

    /// <summary>Verilen sütunun ön kutusunun hemen altındaki nokta (form koordinatı).</summary>
    private Point SutunAltiKonumu(int sutun)
    {
        var (hucre, x0, y0) = IzgaraOlculeri(tahta);
        int x = tahta.Left + x0 + sutun * hucre + (hucre - UcanBoyut) / 2;
        int y = tahta.Top + y0 + yonetici.Alan.Satir * hucre + 2;
        return new Point(x, y);
    }

    /// <summary>Uçanı hedefe biraz yaklaştırır; vardıysa true döner.</summary>
    private bool HedefeIlerle()
    {
        float dx = ucanHedef.X - ucanKonum.X;
        float dy = ucanHedef.Y - ucanKonum.Y;
        bool vardi = Math.Abs(dx) < 3 && Math.Abs(dy) < 3;

        ucanKonum = vardi
            ? ucanHedef
            : new PointF(ucanKonum.X + dx * 0.25f, ucanKonum.Y + dy * 0.25f);
        ucan.Location = Point.Round(ucanKonum);
        return vardi;
    }

    private void UcaniKaldir()
    {
        animTimer.Stop();
        ucan.Visible = false;
        ucanTemizleyici = null;
    }

    private void AnimTick(object? sender, EventArgs e)
    {
        if (!HedefeIlerle())
            return;

        if (donuyor)
        {
            UcaniKaldir();
            Yenile();
            SonucKontrol();
            return;
        }

        if (--bekleme > 0)
            return;
        bekleme = BeklemeTiki;

        yonetici.Adim();

        if (yonetici.Calisiyor)
        {
            durumMesaji = $"{aktifTanim} {yonetici.SonHamleTemizlenen} kutu temizledi... (zincir devam ediyor)";
            ucanHedef = SutunAltiKonumu(ucanTemizleyici!.HedefSutun(yonetici.Alan) is int s && s >= 0 ? s : 0);
        }
        else
        {
            durumMesaji = $"{aktifTanim}: {yonetici.SonHamleTemizlenen} kutu temizlendi. Yeni bir temizleyici seç.";
            if (yonetici.Durum != OyunDurumu.Devam)
                sureTimer.Stop();
            DonuseGec();
        }

        Yenile();
    }

    /// <summary>Kapasitesi kalan yuvasına döner; biten ekrandan ayrılır.</summary>
    private void DonuseGec()
    {
        donuyor = true;
        int sira = yonetici.Aktif.ToList().IndexOf(ucanTemizleyici!);
        if (sira >= 0)
        {
            Rectangle yuva = YuvaDikdortgeni(sira);
            int fark = (YuvaBoyut - UcanBoyut) / 2;
            ucanHedef = new Point(temizleyiciPanel.Left + yuva.X + fark, temizleyiciPanel.Top + yuva.Y + fark);
        }
        else
        {
            ucanHedef = new Point(ClientSize.Width, ucan.Top);
        }
    }

    private void SonucKontrol()
    {
        if (yonetici.Durum == OyunDurumu.Devam || sonucGosterildi)
            return;

        sonucGosterildi = true;
        sureTimer.Stop();
        UcaniKaldir();

        if (yonetici.Skor > 0)
            SkorDeposu.Kaydet(yonetici.Skor, yonetici.Seviye.KisaAd);
        yuksekSkorlar = SkorDeposu.EnYuksekler(5);

        string mesaj;
        string baslik;
        if (yonetici.KazandiMi())
        {
            baslik = "Tebrikler, kazandınız!";
            mesaj = $"{baslik}\n\n" +
                    $"Hamle sayısı: {yonetici.Hamle}\n" +
                    $"Kutu puanı: {yonetici.Skor - yonetici.BonusPuan}\n" +
                    $"Süre bonusu: +{yonetici.BonusPuan} ({yonetici.KalanSure} sn)\n" +
                    $"Toplam skor: {yonetici.Skor}\n" +
                    $"Rütbe: {yonetici.Rutbe()}";
            durumMesaji = "Tüm kutular temizlendi!";
        }
        else
        {
            string neden = yonetici.KalanSure <= 0
                ? "Süre doldu!"
                : "Hamle yapabilecek temizleyici kalmadı!";
            baslik = "Kaybettiniz";
            mesaj = $"{neden}\n\n" +
                    $"Kalan kutu: {yonetici.Alan.ToplamKalan}\n" +
                    $"Hamle sayısı: {yonetici.Hamle}\n" +
                    $"Toplam skor: {yonetici.Skor}\n" +
                    $"Rütbe: {yonetici.Rutbe()}";
            durumMesaji = neden;
        }

        Yenile();
        DialogResult sonuc = MessageBox.Show(mesaj + "\n\nYeni oyun başlatılsın mı?", "Oyun Bitti",
            MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (sonuc == DialogResult.Yes)
            YeniOyun();
    }

    // ------------------------------------------------------------ Çizim: ortak

    private void KartCiz(Graphics g, Control c, string baslik)
    {
        var r = new Rectangle(0, 0, c.Width - 1, c.Height - 1);
        using var yol = Cizim.YuvarlakYol(r, 10);
        using var dolgu = new SolidBrush(Kart);
        using var kalem = new Pen(Kenar);
        g.FillPath(dolgu, yol);
        g.DrawPath(kalem, yol);

        if (baslik.Length > 0)
        {
            using var firca = new SolidBrush(Soluk);
            g.DrawString(baslik, fBaslik, firca, 14, 11);
        }
    }

    private void DegerSatiri(Graphics g, Control c, string etiket, string deger, int y, Color renk)
    {
        using var soluk = new SolidBrush(Soluk);
        using var firca = new SolidBrush(renk);
        using var sag = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString(etiket, fMetin, soluk, 14, y + 2);
        g.DrawString(deger, fDeger, firca, new RectangleF(0, y, c.Width - 14, 26), sag);
    }

    // ------------------------------------------------------------ Çizim: paneller

    private void SolCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "DURUM");
        DegerSatiri(g, c, "Skor", yonetici.Skor.ToString(), 38, Color.FromArgb(241, 196, 15));
        DegerSatiri(g, c, "Hamle", yonetici.Hamle.ToString(), 72, Color.White);
        DegerSatiri(g, c, "Kalan Kutu", yonetici.Alan.ToplamKalan.ToString(), 106, Color.White);
        DegerSatiri(g, c, "Bekleyen", yonetici.BekleyenSayisi.ToString(), 140, Color.White);
    }

    private void SureCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "SÜRE (Timer)");
        int sn = yonetici.KalanSure;
        string metin = $"{sn / 60:00}:{sn % 60:00}";
        Color renk = sn <= 15 ? Color.FromArgb(231, 76, 60) : Color.FromArgb(241, 196, 15);
        using var firca = new SolidBrush(renk);
        Cizim.Ortala(g, metin, fSure, firca, new RectangleF(0, 30, c.Width, 65));
    }

    private void TurCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "TÜR AÇIKLAMASI");
        using var yazi = new SolidBrush(Color.White);

        // Normal
        var normal = new Rectangle(14, 40, 16, 16);
        using (var yol = Cizim.YuvarlakYol(normal, 3))
        using (var f = new SolidBrush(RenkYardimci.Getir(Renk.Mavi)))
            g.FillPath(f, yol);
        g.DrawString("Normal: kendi rengi", fMetin, yazi, 38, 38);

        // Joker
        var joker = new Rectangle(14, 65, 16, 16);
        using (var yol = Cizim.YuvarlakYol(joker, 3))
        using (var f = new LinearGradientBrush(joker, Color.FromArgb(231, 76, 60), Color.FromArgb(155, 89, 182), 45f))
            g.FillPath(f, yol);
        g.DrawString("Joker: her renk", fMetin, yazi, 38, 63);

        // Bomba
        var bomba = new Rectangle(14, 90, 16, 16);
        using (var yol = Cizim.YuvarlakYol(bomba, 3))
        using (var f = new SolidBrush(Color.FromArgb(30, 30, 35)))
        using (var k = new Pen(Color.FromArgb(231, 76, 60), 2f))
        {
            g.FillPath(f, yol);
            g.DrawPath(k, yol);
        }
        g.DrawString("Bomba: tüm ön sıra", fMetin, yazi, 38, 88);
    }

    private void NasilCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "NASIL OYNANIR?");
        using var firca = new SolidBrush(Color.FromArgb(205, 214, 228));
        string metin =
            "Alttaki bir temizleyiciye tıkla. Temizleyici ön sıradaki kendi rengindeki kutuları, " +
            "kapasitesi bitene kadar temizler.\n\n" +
            "Bir kutu gidince arkadaki öne geçer; aynı renkse zincirleme temizlenir.\n\n" +
            "Süre bitmeden tüm kutuları temizle!";
        g.DrawString(metin, fMetin, firca, new RectangleF(14, 36, c.Width - 28, c.Height - 44));
    }

    private void KalanRenkCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "KALAN RENKLER");
        int y = 42;
        int enFazla = Math.Max(1, yonetici.BaslangicRenk.Values.Max());

        foreach (var cift in yonetici.BaslangicRenk)
        {
            int kalan = yonetici.Alan.KalanSayi(cift.Key);
            Color renk = RenkYardimci.Getir(cift.Key);

            using var kare = new SolidBrush(renk);
            using var yazi = new SolidBrush(Color.White);
            using var sag = new StringFormat { Alignment = StringAlignment.Far };
            g.FillRectangle(kare, 14, y + 4, 12, 12);
            g.DrawString(RenkYardimci.Ad(cift.Key), fMetin, yazi, 32, y);

            int cubukX = 92;
            int cubukGenislik = c.Width - cubukX - 34;
            using var zemin = new SolidBrush(Color.FromArgb(24, 31, 42));
            g.FillRectangle(zemin, cubukX, y + 7, cubukGenislik, 6);
            g.FillRectangle(kare, cubukX, y + 7, cubukGenislik * kalan / enFazla, 6);
            g.DrawString(kalan.ToString(), fMetin, yazi, new RectangleF(0, y, c.Width - 12, 22), sag);
            y += 32;
        }
    }

    private void SkorCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "EN YÜKSEK SKORLAR");
        using var yazi = new SolidBrush(Color.White);
        using var soluk = new SolidBrush(Soluk);

        if (yuksekSkorlar.Count == 0)
        {
            g.DrawString("Henüz skor yok.", fMetin, soluk, 14, 42);
            return;
        }

        int y = 42;
        for (int i = 0; i < yuksekSkorlar.Count; i++)
        {
            g.DrawString($"{i + 1}.", fMetin, soluk, 14, y);
            g.DrawString(yuksekSkorlar[i].Skor.ToString(), fDeger, yazi, 38, y - 2);
            g.DrawString(yuksekSkorlar[i].Seviye, fMetin, soluk, 112, y);
            y += 32;
        }
    }

    // ------------------------------------------------------------ Çizim: oyun alanı

    /// <summary>Izgaranın hücre boyutu ve sol üst köşesi (tahta paneline göre).</summary>
    private (int Hucre, int X0, int Y0) IzgaraOlculeri(Control c)
    {
        OyunAlani alan = yonetici.Alan;
        int hucre = Math.Min((c.Width - 30) / alan.SutunSayisi, (c.Height - 56) / alan.Satir);
        return (hucre, (c.Width - hucre * alan.SutunSayisi) / 2, 14);
    }

    private void TahtaCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "");
        OyunAlani alan = yonetici.Alan;
        var (hucre, x0, y0) = IzgaraOlculeri(c);
        int genislik = hucre * alan.SutunSayisi;
        int yukseklik = hucre * alan.Satir;

        // Ön sıra vurgusu
        var onSira = new Rectangle(x0 - 2, y0 + (alan.Satir - 1) * hucre - 2, genislik + 4, hucre + 4);
        using (var yol = Cizim.YuvarlakYol(onSira, 8))
        using (var kalem = new Pen(Color.FromArgb(120, 255, 255, 255), 2f) { DashStyle = DashStyle.Dash })
            g.DrawPath(kalem, yol);

        for (int s = 0; s < alan.SutunSayisi; s++)
        {
            for (int i = 0; i < alan.SutunUzunluk(s); i++)
            {
                int satir = alan.Satir - 1 - i; // 0. kutu en altta (ön sırada)
                var r = new Rectangle(x0 + s * hucre + 3, y0 + satir * hucre + 3, hucre - 6, hucre - 6);
                NesneCiz(g, alan.KutuAl(s, i), r);
            }
        }

        using var ipucu = new SolidBrush(Soluk);
        Cizim.Ortala(g, "▲  ÖN SIRA — temizleyiciler yalnızca bu kutulara ulaşır  ▲", fBaslik, ipucu,
            new RectangleF(0, y0 + yukseklik + 8, c.Width, 24));
    }

    /// <summary>
    /// Interface tipinde parametre: Kutu da Temizleyici de ICizilebilir uyguladığı için
    /// birbirinden bağımsız bu iki sınıf aynı metotla çizilir.
    /// </summary>
    private static void NesneCiz(Graphics g, ICizilebilir nesne, Rectangle alan)
    {
        nesne.Ciz(g, alan);
    }

    private static Rectangle YuvaDikdortgeni(int sira) =>
        new Rectangle(6 + sira * (YuvaBoyut + YuvaAralik), 10, YuvaBoyut, YuvaBoyut);

    private void TemizleyiciCiz(Graphics g, Control c)
    {
        KartCiz(g, c, "");

        for (int i = 0; i < yonetici.Aktif.Count; i++)
        {
            Temizleyici t = yonetici.Aktif[i];
            Rectangle r = YuvaDikdortgeni(i);

            // Yukarıdaki temizleyicinin yuvası boş görünür.
            if (t == ucanTemizleyici)
            {
                using var yol = Cizim.YuvarlakYol(r, 16);
                using var kalem = new Pen(Soluk, 2f) { DashStyle = DashStyle.Dash };
                g.DrawPath(kalem, yol);
                continue;
            }
            NesneCiz(g, t, r);

            // Kısayol numarası
            using var rozet = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
            using var numara = new SolidBrush(Color.White);
            g.FillEllipse(rozet, r.X + 5, r.Y + 5, 18, 18);
            Cizim.Ortala(g, (i + 1).ToString(), fBaslik, numara, new RectangleF(r.X + 5, r.Y + 5, 18, 18));
        }

        // Kuyruk
        using var soluk = new SolidBrush(Soluk);
        g.DrawString("Sıradaki temizleyiciler (Queue):", fBaslik, soluk, 12, 122);

        int x = 215;
        int goruntulenen = 0;
        int toplam = yonetici.BekleyenSayisi;
        foreach (Temizleyici t in yonetici.Bekleyen)
        {
            if (x + 28 > c.Width - 40)
                break;
            NesneCiz(g, t, new Rectangle(x, 118, 26, 26));
            x += 31;
            goruntulenen++;
        }
        if (goruntulenen < toplam)
            g.DrawString($"+{toplam - goruntulenen}", fBaslik, soluk, x, 123);
    }
}

/// <summary>Titremeyi önlemek için çift tamponlu panel.</summary>
public class CizimPaneli : Panel
{
    public CizimPaneli()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }
}
