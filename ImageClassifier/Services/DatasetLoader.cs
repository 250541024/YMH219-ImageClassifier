using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ImageClassifier.Models;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Etiketli görüntü klasörünü okur. Beklenen yapı: her sınıf için bir alt klasör,
    /// klasör adı sınıfın etiketidir:
    ///     dataset\train\Elma\*.jpg
    ///     dataset\train\Muz\*.jpg
    /// </summary>
    public class DatasetLoader
    {
        /// <summary>Son yüklemede okunamadığı için atlanan dosya sayısı.</summary>
        public int SkippedCount { get; private set; }

        public List<ImageInput> Load(string folder)
        {
            if (!Directory.Exists(folder))
                throw new ClassifierException("Veri klasörü bulunamadı:\n" + folder);

            SkippedCount = 0;
            var rows = new List<ImageInput>();
            foreach (string classFolder in Directory.GetDirectories(folder).OrderBy(d => d))
            {
                string label = Path.GetFileName(classFolder);
                foreach (string file in Directory.GetFiles(classFolder).Where(ImageFeatureExtractor.IsSupported).OrderBy(f => f))
                {
                    try
                    {
                        rows.Add(new ImageInput { Label = label, Features = ImageFeatureExtractor.Extract(file) });
                    }
                    catch (InvalidImageException)
                    {
                        SkippedCount++; // Tek bir bozuk dosya eğitimi durdurmasın
                    }
                }
            }
            return rows;
        }

        /// <summary>
        /// Varsayılan veri seti klasörünü (dataset\train) arar: uygulama klasöründen başlayıp
        /// üst klasörlere doğru bakılır. Böylece Visual Studio'dan çalıştırınca depo kökündeki
        /// dataset klasörü bulunur. Bulunamazsa null.
        /// </summary>
        public static string FindDefaultDatasetRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "dataset");
                if (Directory.Exists(Path.Combine(candidate, "train")))
                    return candidate;
                dir = dir.Parent;
            }
            return null;
        }
    }
}
