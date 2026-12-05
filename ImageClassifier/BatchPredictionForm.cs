using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier
{
    /// <summary>
    /// Seçilen klasördeki tüm görüntüleri arka planda sınıflandırır, sonuçları tabloda gösterir
    /// ve istenirse CSV dosyasına kaydeder.
    /// </summary>
    public partial class BatchPredictionForm : Form
    {
        private static readonly Color WrongRowColor = Color.FromArgb(254, 226, 226);
        private static readonly Color FailedRowColor = Color.FromArgb(254, 243, 199);
        private static readonly Color ErrorTextColor = Color.FromArgb(185, 28, 28);

        private readonly ClassifierModel model;
        private readonly string folder;
        private CancellationTokenSource cancellation;
        private BatchPredictionSummary summary;
        private bool running;
        private bool closeWhenStopped;

        public BatchPredictionForm(ClassifierModel model, string folder)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.folder = folder;
            InitializeComponent();
            lblFolder.Text = "Klasör (alt klasörler dahil): " + folder;
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            await RunAsync();
        }

        private async Task RunAsync()
        {
            running = true;
            cancellation = new CancellationTokenSource();
            CancellationToken token = cancellation.Token;
            var progress = new Progress<(int Done, int Total)>(p =>
            {
                barProgress.Maximum = p.Total;
                barProgress.Value = p.Done;
                lblSummary.Text = "Tahmin ediliyor… " + p.Done + " / " + p.Total;
            });

            try
            {
                // PredictionEngine aynı anda tek iş parçacığından kullanılmalı; ana pencere bu sırada
                // modal olarak beklediği için model yalnızca bu görev tarafından kullanılır.
                summary = await Task.Run(() => new BatchPredictor(model).Predict(folder, progress, token));
                ShowResults(summary);
            }
            catch (OperationCanceledException)
            {
                lblSummary.Text = "İşlem iptal edildi.";
                lblSummary.ForeColor = ErrorTextColor;
            }
            catch (ClassifierException ex)
            {
                lblSummary.Text = ex.Message.Replace("\n\n", " ").Replace('\n', ' ');
                lblSummary.ForeColor = ErrorTextColor;
                MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                running = false;
                btnClose.Text = "Kapat";
                if (closeWhenStopped) Close();
            }
        }

        private void ShowResults(BatchPredictionSummary result)
        {
            dgvResults.SuspendLayout();
            dgvResults.Rows.Clear();
            foreach (BatchPredictionItem item in result.Items)
            {
                int index = dgvResults.Rows.Add(
                    item.RelativePath,
                    item.ActualLabel ?? "—",
                    item.PredictedLabel ?? "—",
                    item.Confidence.HasValue ? "%" + (item.Confidence.Value * 100).ToString("0.0") : "—",
                    item.IsCorrect.HasValue ? (item.IsCorrect.Value ? "Evet" : "Hayır") : "—",
                    item.Error ?? "");

                DataGridViewRow row = dgvResults.Rows[index];
                if (item.Failed) row.DefaultCellStyle.BackColor = FailedRowColor;
                else if (item.IsCorrect == false) row.DefaultCellStyle.BackColor = WrongRowColor;
            }
            dgvResults.ResumeLayout();
            dgvResults.ClearSelection();

            string text = result.TotalCount + " görüntü " + result.Duration.TotalSeconds.ToString("0.0") + " saniyede tahmin edildi.";
            if (result.Accuracy.HasValue)
                text += "  Doğru: " + result.CorrectCount + " / " + result.LabeledCount +
                        " (%" + (result.Accuracy.Value * 100).ToString("0.0") + ")";
            else
                text += "  (Klasör adları sınıf adı olmadığı için doğruluk hesaplanmadı.)";
            if (result.FailedCount > 0)
                text += "\n" + result.FailedCount + " dosya açılamadı (sarı satırlar).";
            else if (result.LabeledCount > result.CorrectCount)
                text += "\nYanlış tahminler kırmızı satırlarla gösterilir.";

            lblSummary.Text = text;
            btnSaveCsv.Enabled = true;
        }

        private void BtnSaveCsv_Click(object sender, EventArgs e)
        {
            if (summary == null) return;

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Tahmin sonuçlarını kaydet";
                dialog.Filter = "CSV dosyası (*.csv)|*.csv";
                dialog.FileName = CsvExporter.SuggestFileName(DateTime.Now);
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    CsvExporter.Save(summary, dialog.FileName);
                    lblSaved.Text = "Kaydedildi: " + dialog.FileName;
                }
                catch (ClassifierException ex)
                {
                    lblSaved.Text = "";
                    MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (running) cancellation.Cancel();
            else Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Tahmin sürerken pencere kapatılırsa önce görev durdurulur, sonra pencere kapanır
            if (running)
            {
                e.Cancel = true;
                closeWhenStopped = true;
                cancellation.Cancel();
            }
            base.OnFormClosing(e);
        }
    }
}
