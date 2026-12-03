using System.Collections.Generic;
using System.Linq;

namespace ImageClassifier.Models
{
    /// <summary>Bir görüntü için tahmin sonucu: tahmin edilen etiket, güven skoru ve tüm sınıfların skorları.</summary>
    public class PredictionResult
    {
        public PredictionResult(string imagePath, IEnumerable<ClassScore> scores)
        {
            ImagePath = imagePath;
            Scores = scores.OrderByDescending(s => s.Probability).ToList();
        }

        public string ImagePath { get; }

        /// <summary>Tüm sınıfların olasılıkları, büyükten küçüğe sıralı.</summary>
        public IReadOnlyList<ClassScore> Scores { get; }

        public string PredictedLabel => Scores[0].Label;

        /// <summary>Tahmin edilen sınıfın olasılığı (0-1).</summary>
        public float Confidence => Scores[0].Probability;
    }
}
