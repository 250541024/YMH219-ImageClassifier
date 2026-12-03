using Microsoft.ML.Data;

namespace ImageClassifier.Models
{
    /// <summary>ML.NET'in tahmin çıktısı: en olası sınıf ve tüm sınıfların olasılıkları.</summary>
    public class ImagePrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; }

        /// <summary>Her sınıf için olasılık (toplamı 1). Sıra, modelin sınıf sırasıdır.</summary>
        public float[] Score { get; set; }
    }
}
