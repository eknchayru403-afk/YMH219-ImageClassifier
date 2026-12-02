namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly ImageClassifierService _classifierService;
        private readonly ModelTrainerService _trainerService;
        private readonly string _defaultModelPath;
        private string _selectedImagePath = string.Empty;
        private readonly List<PredictionResult> _recordedResults = new List<PredictionResult>();

        public Form1()
        {
            InitializeComponent();
            _classifierService = new ImageClassifierService();
            _trainerService = new ModelTrainerService();

            // Model dosyasını uygulamanın çalıştığı klasörde ve proje kök dizininde arıyoruz
            _defaultModelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "trained_model.zip");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupDataGrids();
            TryAutoLoadModel();
        }

        private void SetupDataGrids()
        {
            dgvSkorlar.Columns.Clear();
            dgvSkorlar.Columns.Add("Category", "Kategori");
            dgvSkorlar.Columns.Add("Score", "Güven Skoru");

            dgvTopluSonuclar.Columns.Clear();
            dgvTopluSonuclar.Columns.Add("FileName", "Dosya Adı");
            dgvTopluSonuclar.Columns.Add("Prediction", "Tahmin");
            dgvTopluSonuclar.Columns.Add("Confidence", "Güven");
        }

        /// <summary>
        /// Uygulama açıldığında mevcut bir trained_model.zip varsa otomatik yükler.
        /// </summary>
        private void TryAutoLoadModel()
        {
            try
            {
                string rootModelPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\trained_model.zip"));

                if (File.Exists(_defaultModelPath))
                {
                    _classifierService.LoadModel(_defaultModelPath);
                    UpdateModelStatus(true, "trained_model.zip (Otomatik yüklendi)");
                }
                else if (File.Exists(rootModelPath))
                {
                    _classifierService.LoadModel(rootModelPath);
                    UpdateModelStatus(true, "trained_model.zip (Proje dizininden yüklendi)");
                }
            }
            catch (Exception ex)
            {
                UpdateModelStatus(false, $"Model yüklenirken hata: {ex.Message}");
            }
        }

        private void UpdateModelStatus(bool isLoaded, string info)
        {
            if (isLoaded)
            {
                lblModelDurum.Text = $"Durum: Aktif Model -> {info}";
                lblModelDurum.ForeColor = Color.DarkGreen;
                lblDurumCubugu.Text = "Model hazır. Görüntü seçerek tahmin yapabilirsiniz.";
            }
            else
            {
                lblModelDurum.Text = $"Durum: {info}";
                lblModelDurum.ForeColor = Color.DarkRed;
            }
        }

        private async void btnModelEgit_Click(object sender, EventArgs e)
        {
            using var folderDialog = new FolderBrowserDialog
            {
                Description = "Alt klasörleri kategori adlarından oluşan ana Veri Seti klasörünü seçin"
            };

            if (folderDialog.ShowDialog() != DialogResult.OK)
                return;

            string datasetPath = folderDialog.SelectedPath;
            string rootSavePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\trained_model.zip"));

            try
            {
                SetControlsEnabled(false);
                lblDurumCubugu.Text = "Model eğitiliyor, lütfen bekleyin (Veri boyutuna göre 1-3 dakika sürebilir)...";
                lblModelDurum.Text = "Durum: Model eğitimi devam ediyor...";
                lblModelDurum.ForeColor = Color.DarkOrange;

                // Arayüzün donmaması için eğitimi arka plan iş parçacığında (Task.Run) çalıştırıyoruz
                var result = await Task.Run(() => _trainerService.TrainAndSaveModel(datasetPath, _defaultModelPath));

                // Hem bin klasörüne hem de GitHub'a eklenebilmesi için proje kök dizinine kopyalıyoruz
                if (Directory.Exists(Path.GetDirectoryName(rootSavePath)))
                {
                    File.Copy(_defaultModelPath, rootSavePath, overwrite: true);
                }

                _classifierService.LoadModel(_defaultModelPath);
                UpdateModelStatus(true, $"Eğitildi ({result.CategoryCount} kategori, {result.TotalImages} görsel)");
                lblDurumCubugu.Text = $"Eğitim tamamlandı! Doğrulama Başarısı: %{result.MicroAccuracy * 100:F2}";

                MessageBox.Show(
                    $"Model eğitimi başarıyla tamamlandı!\n\n" +
                    $"Kategori Sayısı: {result.CategoryCount}\n" +
                    $"Toplam Görsel: {result.TotalImages}\n" +
                    $"Doğrulama Başarısı (Accuracy): %{result.MicroAccuracy * 100:F2}",
                    "Eğitim Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UpdateModelStatus(false, "Eğitim başarısız oldu.");
                lblDurumCubugu.Text = "Eğitim sırasında hata oluştu.";
                MessageBox.Show($"Model eğitimi sırasında hata oluştu:\n{ex.Message}", "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }

        private void btnModelYukle_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Eğitilmiş ML.NET Model Dosyasını Seçin",
                Filter = "ML.NET Model Dosyası (*.zip)|*.zip"
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _classifierService.LoadModel(openFileDialog.FileName);
                UpdateModelStatus(true, Path.GetFileName(openFileDialog.FileName));
            }
            catch (Exception ex)
            {
                UpdateModelStatus(false, "Model yüklenemedi.");
                MessageBox.Show($"Model dosyası yüklenemedi:\n{ex.Message}", "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Sınıflandırılacak Görüntüyü Seçin",
                Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                if (!File.Exists(openFileDialog.FileName))
                    throw new FileNotFoundException("Seçilen dosya bulunamadı.");

                // Dosya kilidini önlemek için görüntüyü bellek akışı (MemoryStream) üzerinden PictureBox'a yüklüyoruz
                byte[] bytes = File.ReadAllBytes(openFileDialog.FileName);
                using var ms = new MemoryStream(bytes);
                pbGorsel.Image?.Dispose();
                pbGorsel.Image = Image.FromStream(ms);

                _selectedImagePath = openFileDialog.FileName;
                lblSonuc.Text = "-";
                lblGuvenSkoru.Text = "-";
                dgvSkorlar.Rows.Clear();
                lblDurumCubugu.Text = $"Seçilen görüntü: {Path.GetFileName(_selectedImagePath)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Görüntü yüklenirken hata oluştu:\n{ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTahminEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_classifierService.IsModelLoaded)
                {
                    MessageBox.Show("Lütfen önce 'Veri Setinden Model Eğit' veya 'Hazır Model Yükle' butonunu kullanarak bir model yükleyin.",
                        "Model Yüklü Değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(_selectedImagePath))
                {
                    MessageBox.Show("Lütfen önce tahmin edilecek bir görüntü seçin.",
                        "Görüntü Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PredictionResult result = _classifierService.PredictSingle(_selectedImagePath);

                lblSonuc.Text = result.PredictedLabel;
                lblGuvenSkoru.Text = result.FormattedTopConfidence;

                dgvSkorlar.Rows.Clear();
                foreach (var score in result.AllScores)
                {
                    dgvSkorlar.Rows.Add(score.Category, score.FormattedScore);
                }

                // Raporlama listesine ve toplu sonuç tablosuna da ekliyoruz
                _recordedResults.Add(result);
                dgvTopluSonuclar.Rows.Add(result.ImageFileName, result.PredictedLabel, result.FormattedTopConfidence);

                lblDurumCubugu.Text = $"Tahmin tamamlandı: {result.ImageFileName} -> {result.PredictedLabel} ({result.FormattedTopConfidence})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Tahmin sırasında hata oluştu:\n{ex.Message}", "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTopluTahmin_Click(object sender, EventArgs e)
        {
            if (!_classifierService.IsModelLoaded)
            {
                MessageBox.Show("Toplu tahmin için önce bir model yüklemeli veya eğitmelisiniz.",
                    "Model Yüklü Değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var folderDialog = new FolderBrowserDialog
            {
                Description = "İçindeki tüm görüntülerin sınıflandırılacağı klasörü seçin"
            };

            if (folderDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var batchResults = _classifierService.PredictBatch(folderDialog.SelectedPath);

                foreach (var item in batchResults)
                {
                    _recordedResults.Add(item);
                    dgvTopluSonuclar.Rows.Add(item.ImageFileName, item.PredictedLabel, item.FormattedTopConfidence);
                }

                lblDurumCubugu.Text = $"Toplu tahmin tamamlandı: {batchResults.Count} görüntü sınıflandırıldı.";
                MessageBox.Show($"{batchResults.Count} adet görüntü başarıyla sınıflandırıldı.", "Toplu Tahmin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Toplu tahmin hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRaporKaydet_Click(object sender, EventArgs e)
        {
            if (_recordedResults.Count == 0)
            {
                MessageBox.Show("Kaydedilecek herhangi bir tahmin sonucu bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Title = "Tahmin Sonuçlarını Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"TahminRaporu_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _classifierService.ExportResultsToFile(_recordedResults, saveDialog.FileName);
                lblDurumCubugu.Text = $"Rapor kaydedildi: {Path.GetFileName(saveDialog.FileName)}";
                MessageBox.Show("Tahmin sonuçları başarıyla dosyaya kaydedildi.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlsEnabled(bool enabled)
        {
            btnModelEgit.Enabled = enabled;
            btnModelYukle.Enabled = enabled;
            btnGorselSec.Enabled = enabled;
            btnTahminEt.Enabled = enabled;
            btnTopluTahmin.Enabled = enabled;
            btnRaporKaydet.Enabled = enabled;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _classifierService.Dispose();
            pbGorsel.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}