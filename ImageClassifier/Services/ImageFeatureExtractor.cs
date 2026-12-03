using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Görüntüyü modelin anlayacağı sayılara çevirir:
    /// görüntü 32x32 piksele küçültülür ve her pikselin kırmızı, yeşil, mavi değerleri
    /// 0-1 arasına ölçeklenerek 3072 elemanlı bir diziye yazılır.
    /// Eğitimde ve tahminde aynı işlem kullanıldığı için model her zaman aynı biçimde veri görür.
    /// </summary>
    public static class ImageFeatureExtractor
    {
        public const int ImageSize = 32;
        public const int FeatureLength = ImageSize * ImageSize * 3;

        public static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff" };

        public const string OpenFileFilter =
            "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff|Tüm dosyalar (*.*)|*.*";

        public static bool IsSupported(string path)
        {
            string ext = Path.GetExtension(path)?.ToLowerInvariant();
            return SupportedExtensions.Contains(ext);
        }

        /// <summary>
        /// Görüntü dosyasını açar. Dosya kilitli kalmasın diye bellekteki bir kopyası döndürülür.
        /// </summary>
        /// <exception cref="InvalidImageException">Dosya yok, desteklenmiyor veya görüntü değil.</exception>
        public static Bitmap LoadImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new InvalidImageException(path, "Görüntü dosyası bulunamadı.");
            if (!IsSupported(path))
                throw new InvalidImageException(path, "Bu dosya türü desteklenmiyor (" + Path.GetExtension(path) + "). Desteklenenler: " +
                                                      string.Join(", ", SupportedExtensions));

            try
            {
                using (var stream = new MemoryStream(File.ReadAllBytes(path)))
                using (Image image = Image.FromStream(stream))
                {
                    return new Bitmap(image);
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException || ex is ExternalException)
            {
                // GDI+ bozuk veya görüntü olmayan dosyalarda ArgumentException / OutOfMemoryException fırlatır
                throw new InvalidImageException(path, "Dosya açılamadı: geçerli bir görüntü değil veya bozuk.", ex);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new InvalidImageException(path, "Dosya okunamadı: " + ex.Message, ex);
            }
        }

        /// <summary>Dosyadan özellik dizisi çıkarır.</summary>
        public static float[] Extract(string path)
        {
            using (Bitmap image = LoadImage(path))
                return Extract(image);
        }

        /// <summary>Bellekteki bir görüntüden özellik dizisi çıkarır.</summary>
        public static float[] Extract(Bitmap image)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));

            using (var small = new Bitmap(ImageSize, ImageSize, PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(small))
                {
                    g.Clear(Color.White); // Saydam pikseller beyaz sayılsın (veri seti beyaz arka planlı)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(image, 0, 0, ImageSize, ImageSize);
                }

                var data = small.LockBits(new Rectangle(0, 0, ImageSize, ImageSize), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                try
                {
                    var bytes = new byte[data.Stride * ImageSize];
                    Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);

                    var features = new float[FeatureLength];
                    int i = 0;
                    for (int y = 0; y < ImageSize; y++)
                    {
                        int row = y * data.Stride;
                        for (int x = 0; x < ImageSize; x++)
                        {
                            int p = row + x * 3; // Bellekte sıra: mavi, yeşil, kırmızı
                            features[i++] = bytes[p + 2] / 255f;
                            features[i++] = bytes[p + 1] / 255f;
                            features[i++] = bytes[p] / 255f;
                        }
                    }
                    return features;
                }
                finally
                {
                    small.UnlockBits(data);
                }
            }
        }
    }
}
