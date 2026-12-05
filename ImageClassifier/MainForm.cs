using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier
{
    /// <summary>
    /// Ana pencere. Kullanıcı bir görüntü seçer; görüntü PictureBox'ta gösterilir,
    /// ClassifierModel ile tahmin alınır ve sonuç (etiket + güven skoru) ekrana yazılır.
    /// Makine öğrenmesi işleri Services klasöründeki sınıflardadır; form yalnızca arayüzü yönetir.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color ReadyColor = Color.FromArgb(22, 163, 74);
        private static readonly Color BusyColor = Color.FromArgb(217, 119, 6);
        private static readonly Color ErrorColor = Color.FromArgb(220, 38, 38);

        private readonly ClassifierModel model = new ClassifierModel();
        private bool training;

        public MainForm()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadModel(ClassifierModel.DefaultModelPath, showErrors: true);
        }

        // ---------------------------------------------------------------
        //  Model
        // ---------------------------------------------------------------

        private void LoadModel(string path, bool showErrors)
        {
            try
            {
                model.Load(path);
                tsslStatus.Text = "Model yüklendi: " + path;
            }
            catch (ModelException ex)
            {
                tsslStatus.Text = "Model yüklenemedi.";
                if (showErrors) ShowError(ex.Message);
            }
            UpdateModelUi();
        }

        private async void BtnTrain_Click(object sender, EventArgs e)
        {
            string datasetRoot = DatasetLoader.FindDefaultDatasetRoot();
            if (datasetRoot == null)
            {
                ShowError("Veri seti klasörü (dataset\\train) bulunamadı.\n\n" +
                          "Önce depo kökünde şu komutu çalıştırın:\n" +
                          "powershell -ExecutionPolicy Bypass -File scripts\\veri-seti-indir.ps1");
                return;
            }

            training = true;
            UpdateModelUi();
            var progress = new Progress<string>(message => tsslStatus.Text = message);
            try
            {
                // Eğitim birkaç saniye sürer; arayüz donmasın diye arka planda çalıştırılır
                string target = ClassifierModel.UserModelPath;
                TrainingResult result = await Task.Run(() => new ModelTrainer().Train(datasetRoot, target, progress));

                training = false;
                LoadModel(result.ModelPath, showErrors: true);
                tsslStatus.Text = "Model eğitildi ve kaydedildi (" + result.Duration.TotalSeconds.ToString("0.0") + " sn): " + result.ModelPath;

                string message = result.TrainImageCount + " görüntü ve " + result.Classes.Count + " sınıfla eğitildi.";
                if (result.Accuracy.HasValue)
                    message += "\nTest doğruluğu: %" + (result.Accuracy.Value * 100).ToString("0.0") +
                               " (" + result.TestImageCount + " test görüntüsü)";
                if (result.SkippedImageCount > 0)
                    message += "\n" + result.SkippedImageCount + " görüntü okunamadığı için atlandı.";
                MessageBox.Show(this, message, "Model eğitildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ClassifierException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                // ML.NET'in beklenmeyen hataları da uygulamayı kapatmasın
                ShowError("Model eğitilemedi:\n" + ex.Message);
            }
            finally
            {
                training = false;
                UpdateModelUi();
            }
        }

        private void UpdateModelUi()
        {
            if (training)
            {
                SetStatus("●  EĞİTİLİYOR…", BusyColor);
            }
            else if (model.IsLoaded)
            {
                SetStatus("●  MODEL HAZIR", ReadyColor);
                lblModelInfo.Text =
                    "Sınıflar (" + model.Classes.Count + "): " + string.Join(", ", SortedClasses()) + "\n\n" +
                    "Dosya: " + Path.GetFileName(model.ModelPath) +
                    (model.ModelPath == ClassifierModel.UserModelPath ? " (uygulamada eğitildi)" : " (hazır model)") + "\n" +
                    "Yöntem: 32x32 RGB pikseller + LbfgsMaximumEntropy";
            }
            else
            {
                SetStatus("●  MODEL YOK", ErrorColor);
                lblModelInfo.Text = "Model yüklenemedi. Veri setini indirip \"Modeli Eğit\" ile yeni bir model oluşturun.";
            }

            btnSelectImage.Enabled = model.IsLoaded && !training;
            btnBatch.Enabled = model.IsLoaded && !training;
            btnTrain.Enabled = !training;
            btnTrain.Text = model.IsLoaded ? "Modeli Veri Setiyle Yeniden Eğit" : "Modeli Eğit";
        }

        // ---------------------------------------------------------------
        //  Görüntü seçme ve tahmin
        // ---------------------------------------------------------------

        private void BtnSelectImage_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Sınıflandırılacak görüntüyü seçin";
                dialog.Filter = ImageFeatureExtractor.OpenFileFilter;
                string testFolder = DatasetLoader.FindDefaultDatasetRoot();
                if (testFolder != null && Directory.Exists(Path.Combine(testFolder, "test")))
                    dialog.InitialDirectory = Path.Combine(testFolder, "test");

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    ClassifyImage(dialog.FileName);
            }
        }

        private void BtnBatch_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Toplu tahmin yapılacak klasörü seçin (alt klasörler de taranır)";
                dialog.UseDescriptionForTitle = true;
                string datasetRoot = DatasetLoader.FindDefaultDatasetRoot();
                if (datasetRoot != null && Directory.Exists(Path.Combine(datasetRoot, "test")))
                    dialog.InitialDirectory = Path.Combine(datasetRoot, "test");

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                tsslStatus.Text = "Toplu tahmin: " + dialog.SelectedPath;
                using (var batchForm = new BatchPredictionForm(model, dialog.SelectedPath))
                    batchForm.ShowDialog(this);
            }
        }

        private void ClassifyImage(string path)
        {
            try
            {
                Bitmap image = ImageFeatureExtractor.LoadImage(path); // Geçersiz dosyada hata burada yakalanır
                ShowImage(image);
                lblImageInfo.Text = Path.GetFileName(path) + "  (" + image.Width + "x" + image.Height + ")";

                PredictionResult result = model.Predict(path);
                ShowPrediction(result);
                tsslStatus.Text = "Tahmin: " + result.PredictedLabel + " (%" + (result.Confidence * 100).ToString("0.0") + ") ← " + path;
            }
            catch (ClassifierException ex)
            {
                // Önceki görüntü ve tahmin ekranda kalırsa yeni dosyanın sonucu sanılabilir
                ShowImage(null);
                ClearPrediction();
                lblImageInfo.Text = "Görüntü açılamadı: " + Path.GetFileName(path);
                tsslStatus.Text = "Görüntü açılamadı: " + path;
                ShowError(ex.Message);
            }
        }

        private void ShowImage(Bitmap image)
        {
            Image old = pbImage.Image;
            pbImage.Image = image;
            old?.Dispose();
        }

        private void ShowPrediction(PredictionResult result)
        {
            lblPredictedLabel.Text = result.PredictedLabel;
            lblConfidence.Text = "Güven skoru: %" + (result.Confidence * 100).ToString("0.0");
            barConfidence.Value = (int)Math.Round(result.Confidence * 100);

            // Tüm sınıflar, olasılığı yüksekten düşüğe (PredictionResult zaten sıralı verir)
            lstScores.BeginUpdate();
            lstScores.Items.Clear();
            foreach (ClassScore score in result.Scores)
                lstScores.Items.Add(score);
            lstScores.EndUpdate();
        }

        private void ClearPrediction()
        {
            lblPredictedLabel.Text = "—";
            lblConfidence.Text = "Güven skoru: —";
            barConfidence.Value = 0;
            lstScores.Items.Clear();
        }

        /// <summary>
        /// Skor listesinin her satırını çizer: sınıf adı, olasılık çubuğu ve yüzde.
        /// En olası sınıf (ilk satır) yeşil, diğerleri gri çubukla gösterilir.
        /// </summary>
        private void LstScores_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || !(lstScores.Items[e.Index] is ClassScore score)) return;

            Rectangle row = e.Bounds;
            Graphics g = e.Graphics;
            bool top = e.Index == 0;
            Color textColor = top ? Color.FromArgb(21, 128, 61) : Color.FromArgb(51, 65, 85);

            using (var font = new Font(lstScores.Font, top ? FontStyle.Bold : FontStyle.Regular))
            {
                var nameRect = new Rectangle(row.X + 2, row.Y, 92, row.Height);
                TextRenderer.DrawText(g, score.Label, font, nameRect, textColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                string percent = "%" + (score.Probability * 100).ToString("0.0");
                var percentRect = new Rectangle(row.Right - 62, row.Y, 60, row.Height);
                TextRenderer.DrawText(g, percent, font, percentRect, textColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
            }

            // Çubuk: arka plan + olasılık kadar dolu kısım
            var barRect = new Rectangle(row.X + 98, row.Y + 8, row.Width - 98 - 70, row.Height - 16);
            using (var back = new SolidBrush(Color.FromArgb(226, 232, 240)))
                g.FillRectangle(back, barRect);
            int filled = (int)Math.Round(barRect.Width * Math.Max(0f, Math.Min(1f, score.Probability)));
            if (filled > 0)
            {
                using (var fill = new SolidBrush(top ? Color.FromArgb(22, 163, 74) : Color.FromArgb(148, 163, 184)))
                    g.FillRectangle(fill, new Rectangle(barRect.X, barRect.Y, filled, barRect.Height));
            }
        }

        // ---------------------------------------------------------------
        //  Yardımcılar
        // ---------------------------------------------------------------

        /// <summary>Sınıf adları Türkçe alfabe sırasıyla (Ç, C'den sonra gelir).</summary>
        private string[] SortedClasses()
        {
            var turkish = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
            return model.Classes.OrderBy(c => c, StringComparer.Create(turkish, ignoreCase: true)).ToArray();
        }

        private void SetStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.BackColor = color;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
