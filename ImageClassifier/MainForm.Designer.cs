namespace ImageClassifier
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            lblStatus = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            pbImage = new System.Windows.Forms.PictureBox();
            lblImageInfo = new System.Windows.Forms.Label();
            btnSelectImage = new System.Windows.Forms.Button();
            btnBatch = new System.Windows.Forms.Button();
            grpPrediction = new System.Windows.Forms.GroupBox();
            lblPredictionTitle = new System.Windows.Forms.Label();
            lblPredictedLabel = new System.Windows.Forms.Label();
            lblConfidence = new System.Windows.Forms.Label();
            barConfidence = new System.Windows.Forms.ProgressBar();
            grpScores = new System.Windows.Forms.GroupBox();
            lstScores = new System.Windows.Forms.ListBox();
            grpModel = new System.Windows.Forms.GroupBox();
            lblModelInfo = new System.Windows.Forms.Label();
            btnTrain = new System.Windows.Forms.Button();
            statusStrip = new System.Windows.Forms.StatusStrip();
            tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            grpPrediction.SuspendLayout();
            grpScores.SuspendLayout();
            grpModel.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblStatus);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1000, 72);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(14, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(250, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Görüntü Sınıflandırma";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblSubtitle.Location = new System.Drawing.Point(16, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(500, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "ML.NET ile eğitilen model, seçilen meyve görüntüsünün hangi sınıfa ait olduğunu tahmin eder.";
            //
            // lblStatus
            //
            lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblStatus.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.White;
            lblStatus.Location = new System.Drawing.Point(744, 16);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(240, 40);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "●  MODEL YÜKLENİYOR…";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pbImage
            //
            pbImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pbImage.BackColor = System.Drawing.Color.White;
            pbImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pbImage.Location = new System.Drawing.Point(14, 86);
            pbImage.Name = "pbImage";
            pbImage.Size = new System.Drawing.Size(560, 520);
            pbImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbImage.TabIndex = 1;
            pbImage.TabStop = false;
            //
            // lblImageInfo
            //
            lblImageInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblImageInfo.AutoEllipsis = true;
            lblImageInfo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblImageInfo.Location = new System.Drawing.Point(14, 612);
            lblImageInfo.Name = "lblImageInfo";
            lblImageInfo.Size = new System.Drawing.Size(560, 20);
            lblImageInfo.TabIndex = 2;
            lblImageInfo.Text = "Bir görüntü seçin.";
            //
            // btnSelectImage
            //
            btnSelectImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSelectImage.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSelectImage.FlatAppearance.BorderSize = 0;
            btnSelectImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnSelectImage.ForeColor = System.Drawing.Color.White;
            btnSelectImage.Location = new System.Drawing.Point(588, 86);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new System.Drawing.Size(196, 46);
            btnSelectImage.TabIndex = 3;
            btnSelectImage.Text = "Görüntü Seç…";
            btnSelectImage.UseVisualStyleBackColor = false;
            btnSelectImage.Click += BtnSelectImage_Click;
            //
            // btnBatch
            //
            btnBatch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnBatch.BackColor = System.Drawing.Color.White;
            btnBatch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBatch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnBatch.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBatch.Location = new System.Drawing.Point(790, 86);
            btnBatch.Name = "btnBatch";
            btnBatch.Size = new System.Drawing.Size(196, 46);
            btnBatch.TabIndex = 7;
            btnBatch.Text = "Toplu Tahmin…";
            btnBatch.UseVisualStyleBackColor = false;
            btnBatch.Click += BtnBatch_Click;
            //
            // grpPrediction
            //
            grpPrediction.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            grpPrediction.Controls.Add(barConfidence);
            grpPrediction.Controls.Add(lblConfidence);
            grpPrediction.Controls.Add(lblPredictedLabel);
            grpPrediction.Controls.Add(lblPredictionTitle);
            grpPrediction.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            grpPrediction.Location = new System.Drawing.Point(588, 144);
            grpPrediction.Name = "grpPrediction";
            grpPrediction.Size = new System.Drawing.Size(398, 160);
            grpPrediction.TabIndex = 4;
            grpPrediction.TabStop = false;
            grpPrediction.Text = "Tahmin";
            //
            // lblPredictionTitle
            //
            lblPredictionTitle.AutoSize = true;
            lblPredictionTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblPredictionTitle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblPredictionTitle.Location = new System.Drawing.Point(14, 26);
            lblPredictionTitle.Name = "lblPredictionTitle";
            lblPredictionTitle.Size = new System.Drawing.Size(120, 15);
            lblPredictionTitle.TabIndex = 0;
            lblPredictionTitle.Text = "Tahmin edilen sınıf:";
            //
            // lblPredictedLabel
            //
            lblPredictedLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblPredictedLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblPredictedLabel.Location = new System.Drawing.Point(10, 44);
            lblPredictedLabel.Name = "lblPredictedLabel";
            lblPredictedLabel.Size = new System.Drawing.Size(376, 50);
            lblPredictedLabel.TabIndex = 1;
            lblPredictedLabel.Text = "—";
            //
            // lblConfidence
            //
            lblConfidence.AutoSize = true;
            lblConfidence.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblConfidence.Location = new System.Drawing.Point(14, 100);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new System.Drawing.Size(120, 19);
            lblConfidence.TabIndex = 2;
            lblConfidence.Text = "Güven skoru: —";
            //
            // barConfidence
            //
            barConfidence.Location = new System.Drawing.Point(16, 128);
            barConfidence.Name = "barConfidence";
            barConfidence.Size = new System.Drawing.Size(366, 20);
            barConfidence.TabIndex = 3;
            //
            // grpScores
            //
            grpScores.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            grpScores.Controls.Add(lstScores);
            grpScores.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            grpScores.Location = new System.Drawing.Point(588, 314);
            grpScores.Name = "grpScores";
            grpScores.Size = new System.Drawing.Size(398, 150);
            grpScores.TabIndex = 6;
            grpScores.TabStop = false;
            grpScores.Text = "Tüm Sınıfların Skorları";
            //
            // lstScores
            //
            lstScores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            lstScores.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            lstScores.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lstScores.IntegralHeight = false;
            lstScores.ItemHeight = 28;
            lstScores.Location = new System.Drawing.Point(12, 24);
            lstScores.Name = "lstScores";
            lstScores.SelectionMode = System.Windows.Forms.SelectionMode.None;
            lstScores.Size = new System.Drawing.Size(374, 116);
            lstScores.TabIndex = 0;
            lstScores.TabStop = false;
            lstScores.DrawItem += LstScores_DrawItem;
            //
            // grpModel
            //
            grpModel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            grpModel.Controls.Add(btnTrain);
            grpModel.Controls.Add(lblModelInfo);
            grpModel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            grpModel.Location = new System.Drawing.Point(588, 474);
            grpModel.Name = "grpModel";
            grpModel.Size = new System.Drawing.Size(398, 172);
            grpModel.TabIndex = 5;
            grpModel.TabStop = false;
            grpModel.Text = "Model (ML.NET)";
            //
            // lblModelInfo
            //
            lblModelInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblModelInfo.Location = new System.Drawing.Point(14, 24);
            lblModelInfo.Name = "lblModelInfo";
            lblModelInfo.Size = new System.Drawing.Size(372, 92);
            lblModelInfo.TabIndex = 0;
            lblModelInfo.Text = "Model henüz yüklenmedi.";
            //
            // btnTrain
            //
            btnTrain.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btnTrain.Location = new System.Drawing.Point(14, 120);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new System.Drawing.Size(372, 40);
            btnTrain.TabIndex = 1;
            btnTrain.Text = "Modeli Veri Setiyle Yeniden Eğit";
            btnTrain.UseVisualStyleBackColor = true;
            btnTrain.Click += BtnTrain_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsslStatus });
            statusStrip.Location = new System.Drawing.Point(0, 658);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(1000, 22);
            statusStrip.TabIndex = 6;
            //
            // tsslStatus
            //
            tsslStatus.Name = "tsslStatus";
            tsslStatus.Size = new System.Drawing.Size(985, 17);
            tsslStatus.Spring = true;
            tsslStatus.Text = "Hazır";
            tsslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1000, 680);
            Controls.Add(statusStrip);
            Controls.Add(grpModel);
            Controls.Add(grpScores);
            Controls.Add(grpPrediction);
            Controls.Add(btnBatch);
            Controls.Add(btnSelectImage);
            Controls.Add(lblImageInfo);
            Controls.Add(pbImage);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(900, 640);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Görüntü Sınıflandırma (ML.NET)";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            grpPrediction.ResumeLayout(false);
            grpPrediction.PerformLayout();
            grpScores.ResumeLayout(false);
            grpModel.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pbImage;
        private System.Windows.Forms.Label lblImageInfo;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Button btnBatch;
        private System.Windows.Forms.GroupBox grpPrediction;
        private System.Windows.Forms.Label lblPredictionTitle;
        private System.Windows.Forms.Label lblPredictedLabel;
        private System.Windows.Forms.Label lblConfidence;
        private System.Windows.Forms.ProgressBar barConfidence;
        private System.Windows.Forms.GroupBox grpScores;
        private System.Windows.Forms.ListBox lstScores;
        private System.Windows.Forms.GroupBox grpModel;
        private System.Windows.Forms.Label lblModelInfo;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
    }
}
