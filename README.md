# Renk Avcıları

Nesneye Yönelik Programlama dönem ödevi olarak geliştirilen, C# Windows Forms ile yazılmış bir bulmaca oyunu.

## Oyun

Ekranın üstünde sütunlar halinde renkli kutular, altında kapasiteleri yazan temizleyiciler bulunur. Bir temizleyiciyi seçince yukarı çıkar ve ön sıradaki kendi rengindeki kutuları tek tek temizler. Her kutuda kapasitesi bir azalır. Temizlenen kutunun arkasındaki kutu öne geçer, aynı renkteyse temizleme zincirleme devam eder. Amaç, süre bitmeden tüm kutuları temizlemektir.

| Temizleyici | Davranışı |
|---|---|
| **Normal** | Yalnızca kendi rengindeki kutuları temizler |
| **Joker** | Her renkten kutuyu temizler, kapasitesi düşüktür (2-3) |
| **Bomba** | Tek kullanımlıktır, ön sıradaki tüm kutuları bir seferde temizler |

- Alt kısımda aynı anda en fazla 5 temizleyici görünür, diğerleri sırada bekler.
- Kendi renginden kutu kalmayan temizleyici otomatik ayrılır.
- Her kutu 10 puandır. Oyun kazanılırsa kalan her saniye için +10 bonus verilir.
- Süre dolarsa ya da görünen temizleyicilerin hiçbiri hamle yapamazsa oyun kaybedilir.
- 3 seviye vardır (Kolay, Orta, Zor). Izgara boyutu, renk sayısı, süre ve Joker sayısı değişir.

**Kısayollar:** `1`-`5` temizleyici seçer, `N` yeni oyun başlatır.

## Ekran görüntüleri

**Ana ekran:** üstte kutu ızgarası, altta kapasiteleri yazan temizleyiciler (Joker ve Bomba dahil), en altta sıradaki temizleyiciler.

![Ana ekran](docs/ekran-ana.png)

**Temizleme anı:** seçilen temizleyici yuvasından kalkıp hedef sütunun altına gider.

![Temizleme anı](docs/ekran-temizleme.png)

**Oyunun ilerleyişi:** skor, hamle, kalan kutu ve süre güncellenir, temizlenen kutuların arkasındakiler öne geçer.

![Oyun ilerleyişi](docs/ekran-oyun.png)

## Çalıştırma

[.NET 8 SDK](https://dotnet.microsoft.com/download) (veya daha yenisi) gerekir. Yalnızca Windows'ta çalışır.

```
dotnet run
```

Ya da `RenkAvcilari.sln` dosyasını Visual Studio'da açıp çalıştırın.

## Sınıf yapısı

| Dosya | Görevi |
|---|---|
| `Temizleyici.cs` | Soyut ana sınıf: renk, kapasite ve ortak davranışlar |
| `NormalTemizleyici.cs`, `JokerTemizleyici.cs`, `BombaTemizleyici.cs` | Temizleyici türleri |
| `Kutu.cs` | Izgaradaki tek bir kutu |
| `OyunAlani.cs` | Kutu ızgarasını yönetir |
| `OyunYoneticisi.cs` | Oyun kuralları, skor, süre, kazanma/kaybetme |
| `Seviye.cs` | Seviye ayarları |
| `SkorDeposu.cs` | En yüksek skorları dosyaya kaydeder ve okur |
| `Arayuzler.cs` | `ITemizleyebilir` ve `ICizilebilir` interface'leri |
| `Renk.cs` | `Renk` enum'u |
| `Form1.cs` | Arayüz, Timer'lar ve çizim |

## OOP kavramları nerede?

| Kavram | Yeri |
|---|---|
| Soyut sınıf | `Temizleyici` (`HedefMi`, `Temizle`, `Ciz` soyuttur) |
| Kalıtım | Normal, Joker ve Bomba `Temizleyici`'den türer, `base` ile üst sınıfı başlatır |
| Interface | `ITemizleyebilir` (`Temizleyici`), `ICizilebilir` (`Temizleyici` ve `Kutu`) |
| Çok biçimlilik | Alt sınıflardaki `override` metotlar, `OyunYoneticisi.HamleKaldiMi` içindeki `foreach` |
| Kapsülleme | `Kapasite { get; private set; }`, yalnızca `protected KapasiteAzalt()` ile azalır |
| Koleksiyonlar | `List<Kutu>` (sütunlar), `Queue<Temizleyici>` (bekleyenler), `Dictionary<Renk,int>` (kalan renk sayıları) |

## Ek özellikler

- En yüksek skorlar dosyaya kaydedilir ve ekranda gösterilir (dosya işlemleri `try-catch` ile yönetilir).
- Temizleyici seçilince yukarı çıkıp kutuları temizleyen animasyon.
