using System;
using System.Collections.Generic;
using System.Linq;

namespace ImageClassifier.Models
{
    /// <summary>Bir klasörün toplu tahmin sonucu ve özet sayılar.</summary>
    public class BatchPredictionSummary
    {
        public BatchPredictionSummary(string folder, IReadOnlyList<string> classes, IReadOnlyList<BatchPredictionItem> items, TimeSpan duration)
        {
            Folder = folder;
            Classes = classes;
            Items = items;
            Duration = duration;
        }

        public string Folder { get; }

        /// <summary>Modelin sınıfları; CSV'de her sınıfın skoru ayrı sütun olur.</summary>
        public IReadOnlyList<string> Classes { get; }

        public IReadOnlyList<BatchPredictionItem> Items { get; }

        public TimeSpan Duration { get; }

        public int TotalCount => Items.Count;

        public int FailedCount => Items.Count(i => i.Failed);

        /// <summary>Gerçek etiketi bilinen (klasör adı bir sınıf olan) başarılı tahmin sayısı.</summary>
        public int LabeledCount => Items.Count(i => i.IsCorrect.HasValue);

        public int CorrectCount => Items.Count(i => i.IsCorrect == true);

        /// <summary>Etiketli görüntülerdeki doğruluk (0-1); etiketli görüntü yoksa null.</summary>
        public double? Accuracy => LabeledCount == 0 ? (double?)null : (double)CorrectCount / LabeledCount;
    }
}
