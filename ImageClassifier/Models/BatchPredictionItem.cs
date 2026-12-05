using System.Collections.Generic;

namespace ImageClassifier.Models
{
    /// <summary>
    /// Toplu tahminde bir dosyanın sonucu. Görüntü açılamadıysa Error doludur, tahmin alanları boştur.
    /// </summary>
    public class BatchPredictionItem
    {
        private BatchPredictionItem(string filePath, string relativePath, string actualLabel)
        {
            FilePath = filePath;
            RelativePath = relativePath;
            ActualLabel = actualLabel;
        }

        public static BatchPredictionItem Success(string filePath, string relativePath, string actualLabel, PredictionResult result)
        {
            return new BatchPredictionItem(filePath, relativePath, actualLabel) { Result = result };
        }

        public static BatchPredictionItem Failure(string filePath, string relativePath, string actualLabel, string error)
        {
            return new BatchPredictionItem(filePath, relativePath, actualLabel) { Error = error };
        }

        public string FilePath { get; }

        /// <summary>Seçilen klasöre göre yol (ör. Çilek\60_100.jpg).</summary>
        public string RelativePath { get; }

        /// <summary>
        /// Dosyanın bulunduğu klasörün adı modelin sınıflarından biriyse o sınıf (gerçek etiket); değilse null.
        /// </summary>
        public string ActualLabel { get; }

        public PredictionResult Result { get; private set; }

        public string Error { get; private set; }

        public bool Failed => Error != null;

        public string PredictedLabel => Result?.PredictedLabel;

        public float? Confidence => Result?.Confidence;

        public IReadOnlyList<ClassScore> Scores => Result?.Scores;

        /// <summary>Gerçek etiket biliniyorsa tahminin doğru olup olmadığı; bilinmiyorsa null.</summary>
        public bool? IsCorrect => Failed || ActualLabel == null ? (bool?)null : ActualLabel == PredictedLabel;
    }
}
