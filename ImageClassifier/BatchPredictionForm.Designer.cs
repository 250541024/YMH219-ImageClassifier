namespace ImageClassifier
{
    partial class BatchPredictionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                cancellation?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblFolder = new System.Windows.Forms.Label();
            barProgress = new System.Windows.Forms.ProgressBar();
            lblSummary = new System.Windows.Forms.Label();
            dgvResults = new System.Windows.Forms.DataGridView();
            colFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colActual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPredicted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colConfidence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCorrect = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colError = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnSaveCsv = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();
            lblSaved = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblFolder);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(900, 64);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(14, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Klasördeki Görüntüleri Toplu Tahmin";
            //
            // lblFolder
            //
            lblFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblFolder.AutoEllipsis = true;
            lblFolder.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblFolder.Location = new System.Drawing.Point(16, 38);
            lblFolder.Name = "lblFolder";
            lblFolder.Size = new System.Drawing.Size(868, 18);
            lblFolder.Text = "Klasör:";
            //
            // barProgress
            //
            barProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            barProgress.Location = new System.Drawing.Point(14, 76);
            barProgress.Name = "barProgress";
            barProgress.Size = new System.Drawing.Size(872, 18);
            barProgress.TabIndex = 1;
            //
            // lblSummary
            //
            lblSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblSummary.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblSummary.Location = new System.Drawing.Point(14, 100);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new System.Drawing.Size(872, 42);
            lblSummary.Text = "Hazırlanıyor…";
            //
            // dgvResults
            //
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AllowUserToResizeRows = false;
            dgvResults.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.BackgroundColor = System.Drawing.Color.White;
            dgvResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colFile, colActual, colPredicted, colConfidence, colCorrect, colError });
            dgvResults.Location = new System.Drawing.Point(14, 148);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new System.Drawing.Size(872, 390);
            dgvResults.TabIndex = 2;
            //
            // columns
            //
            colFile.FillWeight = 31F;
            colFile.HeaderText = "Dosya";
            colFile.Name = "colFile";
            colActual.FillWeight = 14F;
            colActual.HeaderText = "Gerçek Sınıf";
            colActual.Name = "colActual";
            colPredicted.FillWeight = 14F;
            colPredicted.HeaderText = "Tahmin";
            colPredicted.Name = "colPredicted";
            colConfidence.FillWeight = 10F;
            colConfidence.HeaderText = "Güven";
            colConfidence.Name = "colConfidence";
            colCorrect.FillWeight = 12F;
            colCorrect.HeaderText = "Doğru mu";
            colCorrect.Name = "colCorrect";
            colError.FillWeight = 19F;
            colError.HeaderText = "Hata";
            colError.Name = "colError";
            //
            // btnSaveCsv
            //
            btnSaveCsv.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnSaveCsv.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSaveCsv.Enabled = false;
            btnSaveCsv.FlatAppearance.BorderSize = 0;
            btnSaveCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveCsv.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSaveCsv.ForeColor = System.Drawing.Color.White;
            btnSaveCsv.Location = new System.Drawing.Point(14, 550);
            btnSaveCsv.Name = "btnSaveCsv";
            btnSaveCsv.Size = new System.Drawing.Size(210, 38);
            btnSaveCsv.TabIndex = 3;
            btnSaveCsv.Text = "Sonuçları CSV'ye Kaydet…";
            btnSaveCsv.UseVisualStyleBackColor = false;
            btnSaveCsv.Click += BtnSaveCsv_Click;
            //
            // lblSaved
            //
            lblSaved.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSaved.AutoEllipsis = true;
            lblSaved.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            lblSaved.Location = new System.Drawing.Point(234, 550);
            lblSaved.Name = "lblSaved";
            lblSaved.Size = new System.Drawing.Size(500, 38);
            lblSaved.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnClose
            //
            btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnClose.Location = new System.Drawing.Point(746, 550);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(140, 38);
            btnClose.TabIndex = 4;
            btnClose.Text = "İptal";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;
            //
            // BatchPredictionForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(900, 600);
            Controls.Add(lblSaved);
            Controls.Add(btnClose);
            Controls.Add(btnSaveCsv);
            Controls.Add(dgvResults);
            Controls.Add(lblSummary);
            Controls.Add(barProgress);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(700, 450);
            Name = "BatchPredictionForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Toplu Tahmin";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.ProgressBar barProgress;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFile;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActual;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPredicted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConfidence;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCorrect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colError;
        private System.Windows.Forms.Button btnSaveCsv;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblSaved;
    }
}
