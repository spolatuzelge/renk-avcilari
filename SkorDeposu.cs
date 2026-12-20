namespace RenkAvcilari;

/// <summary>Bonus: en yüksek skorları metin dosyasına kaydeder ve okur.</summary>
public static class SkorDeposu
{
    private static readonly string DosyaYolu =
        Path.Combine(AppContext.BaseDirectory, "yuksekskorlar.txt");

    public static void Kaydet(int skor, string seviye)
    {
        try
        {
            File.AppendAllText(DosyaYolu, $"{skor};{seviye}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // Dosya yazılamazsa oyun etkilenmesin.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    public static List<(int Skor, string Seviye)> EnYuksekler(int adet)
    {
        var sonuc = new List<(int, string)>();
        try
        {
            if (!File.Exists(DosyaYolu))
                return sonuc;

            foreach (string satir in File.ReadAllLines(DosyaYolu))
            {
                string[] parca = satir.Split(';');
                if (parca.Length == 2 && int.TryParse(parca[0], out int skor))
                    sonuc.Add((skor, parca[1]));
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        return sonuc.OrderByDescending(x => x.Item1).Take(adet).ToList();
    }
}
