using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Eğitilmiş modeli dosyadan yükler ve görüntüler için tahmin yapar (modelin "tüketilmesi").
    /// </summary>
    public class ClassifierModel
    {
        private readonly MLContext ml = new MLContext();
        private PredictionEngine<ImageInput, ImagePrediction> engine;
        private string[] classLabels = Array.Empty<string>();

        public bool IsLoaded => engine != null;
        public string ModelPath { get; private set; }

        /// <summary>Modelin tanıdığı sınıflar (Score dizisiyle aynı sırada).</summary>
        public IReadOnlyList<string> Classes => classLabels;

        /// <summary>Uygulamayla birlikte gelen (depodaki) hazır model.</summary>
        public static string BundledModelPath => Path.Combine(AppContext.BaseDirectory, "Model", "meyve-modeli.zip");

        /// <summary>Uygulamadan yeniden eğitilen model buraya kaydedilir ve varsa öncelikle kullanılır.</summary>
        public static string UserModelPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-ImageClassifier", "meyve-modeli.zip");

        /// <summary>Kullanıcının eğittiği model varsa onu, yoksa hazır modeli döndürür.</summary>
        public static string DefaultModelPath => File.Exists(UserModelPath) ? UserModelPath : BundledModelPath;

        /// <exception cref="ModelException">Dosya yok veya geçerli bir ML.NET modeli değil.</exception>
        public void Load(string path)
        {
            if (!File.Exists(path))
                throw new ModelException("Model dosyası bulunamadı:\n" + path +
                                         "\n\n\"Modeli Eğit\" ile yeni bir model oluşturabilirsiniz.");
            try
            {
                ITransformer model = ml.Model.Load(path, out _);
                var newEngine = ml.Model.CreatePredictionEngine<ImageInput, ImagePrediction>(model);
                classLabels = ReadClassLabels(newEngine);

                engine?.Dispose();
                engine = newEngine;
                ModelPath = path;
            }
            catch (Exception ex) when (!(ex is ModelException))
            {
                // Bozuk zip, farklı bir modelin dosyası, uyumsuz sütunlar vb.
                throw new ModelException("Model dosyası okunamadı (bozuk veya bu uygulamaya ait değil):\n" + path + "\n" + ex.Message, ex);
            }
        }

        /// <summary>Bir görüntü dosyasının sınıfını tahmin eder.</summary>
        /// <exception cref="InvalidImageException">Görüntü açılamadı.</exception>
        /// <exception cref="ModelException">Model yüklenmemiş.</exception>
        public PredictionResult Predict(string imagePath)
        {
            if (!IsLoaded)
                throw new ModelException("Önce bir model yüklenmeli veya eğitilmeli.");

            float[] features = ImageFeatureExtractor.Extract(imagePath);
            ImagePrediction prediction = engine.Predict(new ImageInput { Features = features });

            var scores = prediction.Score.Select((p, i) => new ClassScore(i < classLabels.Length ? classLabels[i] : "Sınıf " + i, p));
            return new PredictionResult(imagePath, scores);
        }

        /// <summary>
        /// Score dizisinin hangi elemanının hangi sınıfa ait olduğu, modelin çıktı şemasındaki
        /// "SlotNames" bilgisinden okunur.
        /// </summary>
        private static string[] ReadClassLabels(PredictionEngine<ImageInput, ImagePrediction> engine)
        {
            var names = default(VBuffer<ReadOnlyMemory<char>>);
            engine.OutputSchema["Score"].GetSlotNames(ref names);
            return names.DenseValues().Select(n => n.ToString()).ToArray();
        }
    }
}
