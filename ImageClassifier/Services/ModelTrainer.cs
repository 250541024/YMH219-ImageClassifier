using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ImageClassifier.Models;
using Microsoft.ML;

namespace ImageClassifier.Services
{
    /// <summary>
    /// ML.NET ile görüntü sınıflandırma modelini kodla eğitir.
    ///
    /// İşlem hattı (pipeline):
    ///   1. MapValueToKey   : metin etiketleri ("Elma", "Muz"...) sayısal anahtara çevrilir
    ///   2. LbfgsMaximumEntropy : çok sınıflı lojistik regresyon; her sınıf için olasılık üretir
    ///   3. MapKeyToValue   : tahmin edilen anahtar tekrar metin etikete çevrilir
    ///
    /// Görüntülerden özellik çıkarma ImageFeatureExtractor'da yapılır (32x32 RGB pikseller).
    /// </summary>
    public class ModelTrainer
    {
        private readonly MLContext ml = new MLContext(seed: 1); // Sabit tohum: aynı veriyle aynı model

        /// <param name="datasetRoot">İçinde train\ (zorunlu) ve test\ (isteğe bağlı) klasörleri olan klasör.</param>
        /// <param name="modelPath">Eğitilen modelin kaydedileceği .zip dosyası.</param>
        /// <param name="progress">Arayüzde gösterilecek ilerleme mesajları (isteğe bağlı).</param>
        public TrainingResult Train(string datasetRoot, string modelPath, IProgress<string> progress = null)
        {
            var watch = Stopwatch.StartNew();
            var loader = new DatasetLoader();

            progress?.Report("Eğitim görüntüleri okunuyor…");
            List<ImageInput> trainRows = loader.Load(Path.Combine(datasetRoot, "train"));
            int skipped = loader.SkippedCount;

            List<string> classes = trainRows.Select(r => r.Label).Distinct().OrderBy(l => l).ToList();
            if (classes.Count < 2)
                throw new ClassifierException("Eğitim için en az iki sınıf (iki alt klasör) ve bu klasörlerde görüntü gerekir:\n" +
                                              Path.Combine(datasetRoot, "train"));

            progress?.Report("Model eğitiliyor (" + trainRows.Count + " görüntü, " + classes.Count + " sınıf)…");
            IDataView trainData = ml.Data.ShuffleRows(ml.Data.LoadFromEnumerable(trainRows), seed: 1);

            var pipeline = ml.Transforms.Conversion.MapValueToKey("Label")
                .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy(labelColumnName: "Label", featureColumnName: "Features"))
                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            ITransformer model = pipeline.Fit(trainData);

            var result = new TrainingResult
            {
                Classes = classes,
                TrainImageCount = trainRows.Count,
                ModelPath = modelPath
            };

            // Test klasörü varsa model hiç görmediği görüntülerle ölçülür
            string testFolder = Path.Combine(datasetRoot, "test");
            if (Directory.Exists(testFolder))
            {
                progress?.Report("Test görüntüleriyle doğruluk ölçülüyor…");
                List<ImageInput> testRows = loader.Load(testFolder)
                    .Where(r => classes.Contains(r.Label)) // Eğitimde olmayan sınıf ölçülemez
                    .ToList();
                skipped += loader.SkippedCount;

                if (testRows.Count > 0)
                {
                    var metrics = ml.MulticlassClassification.Evaluate(model.Transform(ml.Data.LoadFromEnumerable(testRows)));
                    result.TestImageCount = testRows.Count;
                    result.Accuracy = metrics.MicroAccuracy;
                    result.MacroAccuracy = metrics.MacroAccuracy;
                }
            }

            progress?.Report("Model kaydediliyor…");
            Save(model, trainData.Schema, modelPath);

            result.SkippedImageCount = skipped;
            result.Duration = watch.Elapsed;
            return result;
        }

        private void Save(ITransformer model, DataViewSchema schema, string modelPath)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(modelPath));
                ml.Model.Save(model, schema, modelPath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ModelException("Model dosyası kaydedilemedi:\n" + modelPath + "\n" + ex.Message, ex);
            }
        }
    }
}
