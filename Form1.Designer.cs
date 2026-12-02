namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpModel = new GroupBox();
            btnModelEgit = new Button();
            btnModelYukle = new Button();
            lblModelDurum = new Label();
            grpTekliTahmin = new GroupBox();
            pbGorsel = new PictureBox();
            btnGorselSec = new Button();
            btnTahminEt = new Button();
            lblTahminBaslik = new Label();
            lblSonuc = new Label();
            lblGuvenBaslik = new Label();
            lblGuvenSkoru = new Label();
            lblSkorlarBaslik = new Label();
            dgvSkorlar = new DataGridView();
            grpTopluIslem = new GroupBox();
            btnTopluTahmin = new Button();
            btnRaporKaydet = new Button();
            dgvTopluSonuclar = new DataGridView();
            lblDurumCubugu = new Label();

            grpModel.SuspendLayout();
            grpTekliTahmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbGorsel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).BeginInit();
            grpTopluIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopluSonuclar).BeginInit();
            SuspendLayout();

            // grpModel
            grpModel.Controls.Add(btnModelEgit);
            grpModel.Controls.Add(btnModelYukle);
            grpModel.Controls.Add(lblModelDurum);
            grpModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpModel.Location = new Point(15, 12);
            grpModel.Name = "grpModel";
            grpModel.Size = new Size(950, 75);
            grpModel.TabIndex = 0;
            grpModel.TabStop = false;
            grpModel.Text = "1. ML.NET Model Yönetimi";

            // btnModelEgit
            btnModelEgit.BackColor = Color.FromArgb(37, 99, 235);
            btnModelEgit.FlatStyle = FlatStyle.Flat;
            btnModelEgit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnModelEgit.ForeColor = Color.White;
            btnModelEgit.Location = new Point(15, 28);
            btnModelEgit.Name = "btnModelEgit";
            btnModelEgit.Size = new Size(185, 34);
            btnModelEgit.TabIndex = 0;
            btnModelEgit.Text = "Veri Setinden Model Eğit";
            btnModelEgit.UseVisualStyleBackColor = false;
            btnModelEgit.Click += btnModelEgit_Click;

            // btnModelYukle
            btnModelYukle.BackColor = Color.FromArgb(71, 85, 105);
            btnModelYukle.FlatStyle = FlatStyle.Flat;
            btnModelYukle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnModelYukle.ForeColor = Color.White;
            btnModelYukle.Location = new Point(210, 28);
            btnModelYukle.Name = "btnModelYukle";
            btnModelYukle.Size = new Size(175, 34);
            btnModelYukle.TabIndex = 1;
            btnModelYukle.Text = "Hazır Model Yükle (.zip)";
            btnModelYukle.UseVisualStyleBackColor = false;
            btnModelYukle.Click += btnModelYukle_Click;

            // lblModelDurum
            lblModelDurum.AutoSize = true;
            lblModelDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblModelDurum.ForeColor = Color.DarkRed;
            lblModelDurum.Location = new Point(400, 35);
            lblModelDurum.Name = "lblModelDurum";
            lblModelDurum.Size = new Size(265, 17);
            lblModelDurum.TabIndex = 2;
            lblModelDurum.Text = "Durum: Model henüz yüklenmedi / eğitilmedi.";

            // grpTekliTahmin
            grpTekliTahmin.Controls.Add(pbGorsel);
            grpTekliTahmin.Controls.Add(btnGorselSec);
            grpTekliTahmin.Controls.Add(btnTahminEt);
            grpTekliTahmin.Controls.Add(lblTahminBaslik);
            grpTekliTahmin.Controls.Add(lblSonuc);
            grpTekliTahmin.Controls.Add(lblGuvenBaslik);
            grpTekliTahmin.Controls.Add(lblGuvenSkoru);
            grpTekliTahmin.Controls.Add(lblSkorlarBaslik);
            grpTekliTahmin.Controls.Add(dgvSkorlar);
            grpTekliTahmin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpTekliTahmin.Location = new Point(15, 98);
            grpTekliTahmin.Name = "grpTekliTahmin";
            grpTekliTahmin.Size = new Size(540, 445);
            grpTekliTahmin.TabIndex = 1;
            grpTekliTahmin.TabStop = false;
            grpTekliTahmin.Text = "2. Tekli Görüntü Sınıflandırma";

            // pbGorsel
            pbGorsel.BackColor = Color.FromArgb(241, 245, 249);
            pbGorsel.BorderStyle = BorderStyle.FixedSingle;
            pbGorsel.Location = new Point(15, 30);
            pbGorsel.Name = "pbGorsel";
            pbGorsel.Size = new Size(260, 260);
            pbGorsel.SizeMode = PictureBoxSizeMode.Zoom;
            pbGorsel.TabIndex = 0;
            pbGorsel.TabStop = false;

            // btnGorselSec
            btnGorselSec.BackColor = Color.FromArgb(15, 118, 110);
            btnGorselSec.FlatStyle = FlatStyle.Flat;
            btnGorselSec.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGorselSec.ForeColor = Color.White;
            btnGorselSec.Location = new Point(15, 305);
            btnGorselSec.Name = "btnGorselSec";
            btnGorselSec.Size = new Size(125, 38);
            btnGorselSec.TabIndex = 1;
            btnGorselSec.Text = "Görüntü Seç";
            btnGorselSec.UseVisualStyleBackColor = false;
            btnGorselSec.Click += btnGorselSec_Click;

            // btnTahminEt
            btnTahminEt.BackColor = Color.FromArgb(22, 163, 74);
            btnTahminEt.FlatStyle = FlatStyle.Flat;
            btnTahminEt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTahminEt.ForeColor = Color.White;
            btnTahminEt.Location = new Point(150, 305);
            btnTahminEt.Name = "btnTahminEt";
            btnTahminEt.Size = new Size(125, 38);
            btnTahminEt.TabIndex = 2;
            btnTahminEt.Text = "Tahmin Et";
            btnTahminEt.UseVisualStyleBackColor = false;
            btnTahminEt.Click += btnTahminEt_Click;

            // lblTahminBaslik
            lblTahminBaslik.AutoSize = true;
            lblTahminBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTahminBaslik.ForeColor = Color.DimGray;
            lblTahminBaslik.Location = new Point(290, 32);
            lblTahminBaslik.Name = "lblTahminBaslik";
            lblTahminBaslik.Size = new Size(118, 17);
            lblTahminBaslik.TabIndex = 3;
            lblTahminBaslik.Text = "Tahmin Edilen Sınıf:";

            // lblSonuc
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSonuc.ForeColor = Color.FromArgb(30, 58, 138);
            lblSonuc.Location = new Point(290, 52);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(30, 30);
            lblSonuc.TabIndex = 4;
            lblSonuc.Text = "-";

            // lblGuvenBaslik
            lblGuvenBaslik.AutoSize = true;
            lblGuvenBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblGuvenBaslik.ForeColor = Color.DimGray;
            lblGuvenBaslik.Location = new Point(290, 95);
            lblGuvenBaslik.Name = "lblGuvenBaslik";
            lblGuvenBaslik.Size = new Size(125, 17);
            lblGuvenBaslik.TabIndex = 5;
            lblGuvenBaslik.Text = "Güven Skoru (Olasılık):";

            // lblGuvenSkoru
            lblGuvenSkoru.AutoSize = true;
            lblGuvenSkoru.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGuvenSkoru.ForeColor = Color.FromArgb(22, 163, 74);
            lblGuvenSkoru.Location = new Point(290, 115);
            lblGuvenSkoru.Name = "lblGuvenSkoru";
            lblGuvenSkoru.Size = new Size(24, 25);
            lblGuvenSkoru.TabIndex = 6;
            lblGuvenSkoru.Text = "-";

            // lblSkorlarBaslik
            lblSkorlarBaslik.AutoSize = true;
            lblSkorlarBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSkorlarBaslik.Location = new Point(290, 155);
            lblSkorlarBaslik.Name = "lblSkorlarBaslik";
            lblSkorlarBaslik.Size = new Size(165, 15);
            lblSkorlarBaslik.TabIndex = 7;
            lblSkorlarBaslik.Text = "Tüm Sınıfların Güven Skorları:";

            // dgvSkorlar
            dgvSkorlar.AllowUserToAddRows = false;
            dgvSkorlar.AllowUserToDeleteRows = false;
            dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSkorlar.BackgroundColor = Color.White;
            dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSkorlar.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvSkorlar.Location = new Point(290, 178);
            dgvSkorlar.Name = "dgvSkorlar";
            dgvSkorlar.ReadOnly = true;
            dgvSkorlar.RowHeadersVisible = false;
            dgvSkorlar.Size = new Size(235, 165);
            dgvSkorlar.TabIndex = 8;

            // grpTopluIslem
            grpTopluIslem.Controls.Add(btnTopluTahmin);
            grpTopluIslem.Controls.Add(btnRaporKaydet);
            grpTopluIslem.Controls.Add(dgvTopluSonuclar);
            grpTopluIslem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpTopluIslem.Location = new Point(568, 98);
            grpTopluIslem.Name = "grpTopluIslem";
            grpTopluIslem.Size = new Size(397, 445);
            grpTopluIslem.TabIndex = 2;
            grpTopluIslem.TabStop = false;
            grpTopluIslem.Text = "3. Klasör Bazlı Toplu Tahmin ve Raporlama";

            // btnTopluTahmin
            btnTopluTahmin.BackColor = Color.FromArgb(124, 58, 237);
            btnTopluTahmin.FlatStyle = FlatStyle.Flat;
            btnTopluTahmin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTopluTahmin.ForeColor = Color.White;
            btnTopluTahmin.Location = new Point(15, 30);
            btnTopluTahmin.Name = "btnTopluTahmin";
            btnTopluTahmin.Size = new Size(180, 36);
            btnTopluTahmin.TabIndex = 0;
            btnTopluTahmin.Text = "Klasör Seç ve Toplu Tahmin Et";
            btnTopluTahmin.UseVisualStyleBackColor = false;
            btnTopluTahmin.Click += btnTopluTahmin_Click;

            // btnRaporKaydet
            btnRaporKaydet.BackColor = Color.FromArgb(217, 119, 6);
            btnRaporKaydet.FlatStyle = FlatStyle.Flat;
            btnRaporKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRaporKaydet.ForeColor = Color.White;
            btnRaporKaydet.Location = new Point(205, 30);
            btnRaporKaydet.Name = "btnRaporKaydet";
            btnRaporKaydet.Size = new Size(175, 36);
            btnRaporKaydet.TabIndex = 1;
            btnRaporKaydet.Text = "Sonuçları Dosyaya Kaydet";
            btnRaporKaydet.UseVisualStyleBackColor = false;
            btnRaporKaydet.Click += btnRaporKaydet_Click;

            // dgvTopluSonuclar
            dgvTopluSonuclar.AllowUserToAddRows = false;
            dgvTopluSonuclar.AllowUserToDeleteRows = false;
            dgvTopluSonuclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopluSonuclar.BackgroundColor = Color.White;
            dgvTopluSonuclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopluSonuclar.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvTopluSonuclar.Location = new Point(15, 80);
            dgvTopluSonuclar.Name = "dgvTopluSonuclar";
            dgvTopluSonuclar.ReadOnly = true;
            dgvTopluSonuclar.RowHeadersVisible = false;
            dgvTopluSonuclar.Size = new Size(365, 345);
            dgvTopluSonuclar.TabIndex = 2;

            // lblDurumCubugu
            lblDurumCubugu.AutoSize = true;
            lblDurumCubugu.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblDurumCubugu.ForeColor = Color.FromArgb(71, 85, 105);
            lblDurumCubugu.Location = new Point(18, 552);
            lblDurumCubugu.Name = "lblDurumCubugu";
            lblDurumCubugu.Size = new Size(210, 15);
            lblDurumCubugu.TabIndex = 3;
            lblDurumCubugu.Text = "Hazır. Başlamak için bir model eğitin veya yükleyin.";

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(980, 580);
            Controls.Add(grpModel);
            Controls.Add(grpTekliTahmin);
            Controls.Add(grpTopluIslem);
            Controls.Add(lblDurumCubugu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - ML.NET Görüntü Sınıflandırma Uygulaması";
            Load += Form1_Load;

            grpModel.ResumeLayout(false);
            grpModel.PerformLayout();
            grpTekliTahmin.ResumeLayout(false);
            grpTekliTahmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbGorsel).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).EndInit();
            grpTopluIslem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopluSonuclar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private GroupBox grpModel;
        private Button btnModelEgit;
        private Button btnModelYukle;
        private Label lblModelDurum;
        private GroupBox grpTekliTahmin;
        private PictureBox pbGorsel;
        private Button btnGorselSec;
        private Button btnTahminEt;
        private Label lblTahminBaslik;
        private Label lblSonuc;
        private Label lblGuvenBaslik;
        private Label lblGuvenSkoru;
        private Label lblSkorlarBaslik;
        private DataGridView dgvSkorlar;
        private GroupBox grpTopluIslem;
        private Button btnTopluTahmin;
        private Button btnRaporKaydet;
        private DataGridView dgvTopluSonuclar;
        private Label lblDurumCubugu;
    }
}