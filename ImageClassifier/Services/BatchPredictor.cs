using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using ImageClassifier.Models;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Bir klasördeki (alt klasörler dahil) tüm görüntüleri tek tek sınıflandırır.
    /// Açılamayan dosyalar işlemi durdurmaz; sonuç listesinde hata mesajıyla yer alır.
    /// </summary>
    public class BatchPredictor
    {
        /// <summary>Dosya ve sınıf adlarını Türkçe alfabe sırasıyla karşılaştırır (Ç, C'den sonra gelir).</summary>
        public static readonly StringComparer TurkishComparer = StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), ignoreCase: true);

        private readonly ClassifierModel model;

        public BatchPredictor(ClassifierModel model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        /// <summary>Klasördeki desteklenen görüntü dosyalarını, yollarına göre sıralı döndürür.</summary>
        /// <exception cref="ClassifierException">Klasör yok veya okunamıyor.</exception>
        public static List<string> FindImages(string folder)
        {
            if (!Directory.Exists(folder))
                throw new ClassifierException("Klasör bulunamadı:\n" + folder);
            try
            {
                return Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                                .Where(ImageFeatureExtractor.IsSupported)
                                .OrderBy(p => p, TurkishComparer)
                                .ToList();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ClassifierException("Klasör okunamadı:\n" + folder + "\n" + ex.Message, ex);
            }
        }

        /// <param name="progress">İşlenen dosya sayısı ve toplam dosya sayısı.</param>
        /// <exception cref="ClassifierException">Klasör yok/okunamıyor, içinde görüntü yok veya model yüklenmemiş.</exception>
        /// <exception cref="OperationCanceledException">Kullanıcı işlemi iptal etti.</exception>
        public BatchPredictionSummary Predict(string folder, IProgress<(int Done, int Total)> progress = null, CancellationToken token = default)
        {
            if (!model.IsLoaded)
                throw new ModelException("Önce bir model yüklenmeli veya eğitilmeli.");

            List<string> files = FindImages(folder);
            if (files.Count == 0)
                throw new ClassifierException("Klasörde desteklenen bir görüntü dosyası yok:\n" + folder +
                                              "\n\nDesteklenenler: " + string.Join(", ", ImageFeatureExtractor.SupportedExtensions));

            var classes = new HashSet<string>(model.Classes, StringComparer.OrdinalIgnoreCase);
            var items = new List<BatchPredictionItem>(files.Count);
            var watch = Stopwatch.StartNew();

            for (int i = 0; i < files.Count; i++)
            {
                token.ThrowIfCancellationRequested();

                string file = files[i];
                string relative = Path.GetRelativePath(folder, file);
                string actual = ActualLabelOf(file, classes);
                try
                {
                    items.Add(BatchPredictionItem.Success(file, relative, actual, model.Predict(file)));
                }
                catch (InvalidImageException ex)
                {
                    // Tek bir bozuk dosya yüzünden tüm klasör yarıda kalmasın
                    items.Add(BatchPredictionItem.Failure(file, relative, actual, FirstLine(ex.Message)));
                }
                progress?.Report((i + 1, files.Count));
            }

            watch.Stop();
            return new BatchPredictionSummary(folder, model.Classes.OrderBy(c => c, TurkishComparer).ToList(), items, watch.Elapsed);
        }

        /// <summary>Dosyanın bulunduğu klasörün adı modelin bir sınıfıysa (ör. test\Çilek\...) o sınıfı döndürür.</summary>
        private static string ActualLabelOf(string file, HashSet<string> classes)
        {
            string parent = Path.GetFileName(Path.GetDirectoryName(file));
            return parent != null && classes.TryGetValue(parent, out string label) ? label : null;
        }

        private static string FirstLine(string text)
        {
            int newline = text.IndexOf('\n');
            return newline < 0 ? text : text.Substring(0, newline).TrimEnd();
        }
    }
}
