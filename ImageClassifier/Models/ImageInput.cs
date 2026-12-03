using Microsoft.ML.Data;
using ImageClassifier.Services;

namespace ImageClassifier.Models
{
    /// <summary>
    /// Modele verilen tek bir satır: görüntüden çıkarılan piksel özellikleri ve (eğitimde) etiketi.
    /// Tahmin sırasında Label boş bırakılır.
    /// </summary>
    public class ImageInput
    {
        /// <summary>Görüntünün sınıfı (ör. "Elma"). Eğitimde klasör adından gelir.</summary>
        public string Label { get; set; }

        /// <summary>32x32 RGB piksel değerleri (0-1 arası), toplam 32*32*3 = 3072 sayı.</summary>
        [VectorType(ImageFeatureExtractor.FeatureLength)]
        public float[] Features { get; set; }
    }
}
