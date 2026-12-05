# Görüntü Sınıflandırma (ML.NET Image Classifier)

**Nesne Tabanlı Programlama (YMH 219): Ek Uygulama Ödevi 7**

C#, Windows Forms ve **ML.NET** ile yazılmış bir masaüstü uygulaması. Seçilen bir meyve görüntüsünün hangi sınıfa (**Elma, Muz, Portakal, Çilek**) ait olduğunu tahmin eder. Model, etiketli bir görüntü veri setiyle **kodla eğitilir** (`ModelTrainer`), `.zip` olarak kaydedilir ve uygulama bu modeli yükleyip tahmin alır (`ClassifierModel`). Tahmin edilen sınıf ve güven skoru (olasılık) ekranda gösterilir.

| Öğrenci | Bilgi |
|---|---|
| Adı Soyadı | Berkay Tatar |
| Öğrenci No | 250541024 |

## Ekran Görüntüleri

**Tahmin:** seçilen görüntü PictureBox'ta gösterilir. Tahmin edilen sınıf ve güven skoru sağda yazılır; altında tüm sınıfların olasılıkları yüksekten düşüğe çubuklarla listelenir.

![Tahmin](docs/screenshots/01-tahmin.png)

**Toplu tahmin:** "Toplu Tahmin…" ile seçilen klasördeki (alt klasörler dahil) tüm görüntüler sınıflandırılır. Klasör adı bir sınıf adıysa (ör. `dataset	est\Çilek`) gerçek sınıf olarak kabul edilir ve doğruluk hesaplanır. Yanlış tahminler kırmızı, açılamayan dosyalar sarı satırla gösterilir. Sonuçlar CSV dosyasına kaydedilebilir.

![Toplu tahmin](docs/screenshots/04-toplu-tahmin.png)

**Model eğitimi:** "Modeli Veri Setiyle Yeniden Eğit" düğmesi modeli arka planda eğitir ve test doğruluğunu gösterir.

![Model eğitimi](docs/screenshots/02-model-egitimi.png)

**Hata yönetimi:** desteklenmeyen, bulunamayan veya bozuk bir dosya seçilirse Türkçe bir uyarı çıkar. Önceki görüntü ve tahmin temizlenir; böylece eski sonuç yeni dosyanınmış gibi görünmez.

![Hata yönetimi](docs/screenshots/03-hata.png)

## Kullanılan Teknolojiler ve NuGet Paketleri

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü arayüz (`PictureBox`, `ProgressBar`, `GroupBox`…) |
| **Microsoft.ML** 6.0.0 (NuGet) | Model eğitimi (`LbfgsMaximumEntropy`), değerlendirme ve tahmin (`PredictionEngine`) |
| System.Drawing | Görüntüyü açma, 32x32'ye küçültme ve pikselleri okuma |
| PowerShell | Veri setini indiren `scripts/veri-seti-indir.ps1` betiği |

## Veri Seti ve Eğitim Ortamı

| Bilgi | Değer |
|---|---|
| Veri seti | [Fruits-360](https://github.com/fruits-360/fruits-360-100x100) (Mihai Oltean), lisans **CC BY-SA 4.0** |
| Kullanılan sınıflar | 4: Elma (`Apple Red 1`), Muz (`Banana 1`), Portakal (`Orange 1`), Çilek (`Strawberry 1`) |
| Görüntü sayısı | Sınıf başına 150 eğitim + 50 test = toplam 800 görüntü (100x100 piksel, beyaz arka plan) |
| Özellikler | Görüntü 32x32'ye küçültülür; her pikselin R, G, B değeri 0-1 arası → 3072 sayı |
| Algoritma | Çok sınıflı lojistik regresyon (`LbfgsMaximumEntropy`) |
| Eğitim ortamı | **CPU** (AMD Ryzen 5 7535HS), GPU kullanılmadı; eğitim yaklaşık 3 saniye |
| Sonuç | Test doğruluğu **%95,0** (200 test görüntüsü, model eğitimde bu görüntüleri görmedi) |

Görüntüler depoya eklenmez (`.gitignore` → `/dataset/`); betikle indirilir. Eğitilmiş model ise depodadır (`ImageClassifier/Model/meyve-modeli.zip`, 8 KB). Bu sayede uygulama veri seti indirilmeden de tahmin yapabilir.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022/2026, ".NET masaüstü geliştirme" iş yükü). İnternet bağlantısı yalnızca NuGet paketi ve veri seti indirmek için gerekir.

1. Depoyu klonlayın:
   ```
   git clone https://github.com/250541024/YMH219-ImageClassifier.git
   cd YMH219-ImageClassifier
   ```
2. Uygulamayı çalıştırın (NuGet paketi ilk derlemede otomatik iner):
   ```
   dotnet run --project ImageClassifier
   ```
   veya `ImageClassifier.slnx` dosyasını Visual Studio ile açıp **F5**.
3. **Görüntü Seç…** ile bir meyve görüntüsü seçin. Hazır model hemen tahmin yapar.
4. (İsteğe bağlı) Modeli kendiniz eğitmek için önce veri setini indirin (yaklaşık 3,5 MB, birkaç dakika):
   ```
   powershell -ExecutionPolicy Bypass -File scripts\veri-seti-indir.ps1
   ```
   Ardından uygulamada **Modeli Veri Setiyle Yeniden Eğit** düğmesine basın. Yeni model `%LOCALAPPDATA%\YMH219-ImageClassifier\meyve-modeli.zip` dosyasına kaydedilir ve sonraki açılışlarda bu model kullanılır.

## Temel Özellikler

### Föydeki asgari gereksinimler

| Gereksinim | Uygulamada |
|---|---|
| En az iki kategorili etiketli veri setiyle model eğitilmeli (Model Builder veya kod) | 4 sınıflı Fruits-360 alt kümesi, **kodla** eğitim: `ModelTrainer` |
| Kullanıcı görüntü seçebilmeli, tahmin edilen kategori gösterilmeli | **Görüntü Seç…** → `ClassifierModel.Predict` → büyük yazıyla sınıf adı |
| Seçilen görüntü PictureBox'ta gösterilmeli | `pbImage` (`SizeMode = Zoom`) |
| Tahmin edilen etiket ve güven skoru gösterilmeli | "Güven skoru: %97,1", `ProgressBar` ve tüm sınıfların skor listesi |
| Geçersiz/bulunamayan dosya veya model için hata yönetimi | Bulunamayan, desteklenmeyen veya bozuk görüntü → `InvalidImageException`; eksik veya bozuk model → `ModelException`. Hepsi Türkçe mesajla bildirilir, uygulama kapanmaz. Model yoksa başlıkta "MODEL YOK" yazar. |

### İsteğe bağlı geliştirmeler

- **Üç veya daha fazla kategori:** 4 sınıf (Elma, Muz, Portakal, Çilek)
- **Klasördeki görüntüleri toplu tahmin:** `BatchPredictor` klasörü alt klasörleriyle tarar ve her görüntüyü sınıflandırır. Tahmin arka planda çalışır (ilerleme çubuğu, iptal edilebilir). Bozuk bir dosya işlemi durdurmaz; tabloda hata mesajıyla yer alır. `dataset	est` klasöründeki 200 görüntü 0,2 saniyede tahmin edildi: 190 doğru (%95,0).
- **Sonuçları dosyaya kaydetme:** "Sonuçları CSV'ye Kaydet…" (`CsvExporter`) her görüntü için dosya, gerçek sınıf, tahmin, güven, doğru mu, her sınıfın skoru ve hata sütunlarını yazar. Türkçe Excel'de doğrudan açılsın diye ayraç `;`, ondalık ayracı virgül, kodlama BOM'lu UTF-8'dir. Önerilen dosya adı `tahminler_yyyyMMdd_HHmmss.csv` biçimindedir (depoya eklenmez).
- **Tüm sınıfların güven skorlarını listeleme:** "Tüm Sınıfların Skorları" bölümünde her sınıf, olasılık çubuğu ve yüzdesiyle gösterilir. En olası sınıf yeşil ve kalın yazılır (`ListBox`, `OwnerDrawFixed` ile kendi çizimimiz).

### Ek olarak

- Model, uygulama içinden veri setiyle yeniden eğitilebilir; eğitim arka planda çalışır (arayüz donmaz) ve test doğruluğu gösterilir.
- Başlıktaki gösterge model durumunu gösterir: **MODEL HAZIR**, **EĞİTİLİYOR…**, **MODEL YOK**.
- Model bilgisinde sınıflar Türkçe alfabe sırasıyla yazılır (Çilek, Elma, Muz, Portakal).

## Proje Yapısı

```
YMH219-ImageClassifier/
├── ImageClassifier.slnx
├── scripts/
│   └── veri-seti-indir.ps1          Fruits-360 alt kümesini dataset/ klasörüne indirir
├── docs/screenshots/                README ekran görüntüleri
└── ImageClassifier/
    ├── Program.cs
    ├── MainForm.cs / .Designer.cs   Arayüz: görüntü seçme, tahmin ve skor listesi, eğitim düğmesi
    ├── BatchPredictionForm.cs       Toplu tahmin penceresi: sonuç tablosu, CSV'ye kaydetme
    ├── Model/
    │   └── meyve-modeli.zip         Eğitilmiş hazır model
    ├── Models/
    │   ├── ImageInput.cs            Modele giren satır (Label + 3072 özellik)
    │   ├── ImagePrediction.cs       ML.NET çıktısı (PredictedLabel + Score[])
    │   ├── ClassScore.cs            Bir sınıf ve olasılığı
    │   ├── PredictionResult.cs      Tahmin sonucu (etiket, güven, tüm skorlar)
    │   ├── TrainingResult.cs        Eğitim özeti (sayılar, doğruluk, süre)
    │   ├── BatchPredictionItem.cs   Toplu tahminde bir dosyanın sonucu veya hatası
    │   └── BatchPredictionSummary.cs Toplu tahmin sonuçları ve özet (doğru sayısı, doğruluk)
    └── Services/
        ├── ImageFeatureExtractor.cs Görüntü → 32x32 RGB piksel dizisi
        ├── DatasetLoader.cs         Klasör adlarını etiket olarak okur
        ├── ModelTrainer.cs          ML.NET pipeline'ı: eğitim, değerlendirme, kaydetme
        ├── ClassifierModel.cs       Modeli yükleme ve tahmin (PredictionEngine)
        ├── BatchPredictor.cs        Klasördeki tüm görüntüleri tahmin etme
        ├── CsvExporter.cs           Toplu tahmin sonuçlarını CSV'ye yazma
        └── ClassifierException.cs   InvalidImageException, ModelException
```

### Nesne tabanlı tasarım

| Kavram | Projede |
|---|---|
| **Sorumlulukların ayrılması** | Görüntü işleme (`ImageFeatureExtractor`), veri okuma (`DatasetLoader`), eğitim (`ModelTrainer`), tahmin (`ClassifierModel`) ayrı sınıflarda; form yalnızca arayüzü yönetir. |
| **Kapsülleme** | `ClassifierModel` içindeki `PredictionEngine` ve sınıf listesi dışarıya kapalıdır; dışarıya yalnızca `Load`, `Predict`, `Classes` açılır. |
| **Kalıtım** | `InvalidImageException` ve `ModelException`, ortak `ClassifierException` sınıfından türer; form tek `catch` ile hepsini yakalayabilir. |
| **Veri sınıfları** | `ImageInput` / `ImagePrediction` ML.NET şemasını, `PredictionResult` ise arayüzün ihtiyaç duyduğu sonucu temsil eder. |

## Bilinen Sınırlamalar / Geliştirme Notları

- Yalnızca Windows'ta çalışır (Windows Forms ve System.Drawing).
- Model yalnızca 4 meyve sınıfını tanır. Başka bir nesnenin görüntüsü de bu 4 sınıftan birine atanır ("bilinmeyen" sınıfı yoktur). Bu durumda güven skoru genelde düşük olur.
- Özellikler ham piksellerdir. Veri seti beyaz arka planlı ve meyveler ortalanmış olduğu için iyi çalışır. Karmaşık arka planlı gerçek fotoğraflarda doğruluk düşer. Daha güçlü bir sonuç için ML.NET'in `ImageClassificationTrainer` (ResNet ile transfer öğrenme) kullanılabilir; ancak TensorFlow kütüphanesi ve önceden eğitilmiş model için yaklaşık 500 MB indirme gerektirir.
- Muz ve çilek bazı açılardan karışabilir. Toplu tahminde 200 test görüntüsündeki 10 hatanın 8'i, döndürülmüş çilek görüntülerinin (`r_` ile başlayan dosyalar) muz sanılmasıdır. Ham piksel özellikleri döndürmeye karşı dayanıklı değildir.
