using System;
using System.Drawing;
using System.IO;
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
                    "Sınıflar (" + model.Classes.Count + "): " + string.Join(", ", model.Classes) + "\n\n" +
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
                ClearPrediction();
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
        }

        private void ClearPrediction()
        {
            lblPredictedLabel.Text = "—";
            lblConfidence.Text = "Güven skoru: —";
            barConfidence.Value = 0;
        }

        // ---------------------------------------------------------------
        //  Yardımcılar
        // ---------------------------------------------------------------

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
