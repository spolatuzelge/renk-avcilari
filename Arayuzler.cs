namespace RenkAvcilari;

/// <summary>Kutu temizleyebilen nesnelerin sözleşmesi.</summary>
public interface ITemizleyebilir
{
    /// <summary>Verilen kutuyu temizleyebilir mi?</summary>
    bool HedefMi(Kutu kutu);

    /// <summary>Bir temizleme adımı yapar, temizlenen kutu sayısını döndürür.</summary>
    int Temizle(OyunAlani alan);
}

/// <summary>Kendini verilen dikdörtgene çizebilen nesnelerin sözleşmesi.</summary>
public interface ICizilebilir
{
    void Ciz(Graphics g, Rectangle alan);
}
