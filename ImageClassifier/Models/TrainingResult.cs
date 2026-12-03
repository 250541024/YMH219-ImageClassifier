using System;
using System.Collections.Generic;

namespace ImageClassifier.Models
{
    /// <summary>Model eğitiminin özeti: veri sayıları, sınıflar ve test doğruluğu.</summary>
    public class TrainingResult
    {
        public IReadOnlyList<string> Classes { get; set; }
        public int TrainImageCount { get; set; }
        public int TestImageCount { get; set; }

        /// <summary>Okunamadığı için atlanan görüntü sayısı.</summary>
        public int SkippedImageCount { get; set; }

        /// <summary>Test görüntülerinde doğru tahmin oranı (0-1). Test verisi yoksa null.</summary>
        public double? Accuracy { get; set; }

        /// <summary>Sınıfların doğruluklarının ortalaması (0-1). Test verisi yoksa null.</summary>
        public double? MacroAccuracy { get; set; }

        public TimeSpan Duration { get; set; }
        public string ModelPath { get; set; }
    }
}
