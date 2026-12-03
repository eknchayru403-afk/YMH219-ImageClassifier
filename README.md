# \# YMH 219 - ML.NET Görüntü Sınıflandırma Uygulaması

# 

# \- \*\*Öğrenci Adı Soyadı:\*\* Hayrunnisa Ekinci

# \- \*\*Öğrenci Numarası:\*\* 240541043

# \- \*\*Ders:\*\* YMH 219 - Nesne Tabanlı Programlama

# 

# \## Proje Hakkında

# 

# Bu proje, C# Windows Forms (.NET 10.0) ve \*\*ML.NET\*\* kütüphanesi kullanılarak geliştirilmiş; yerel bir etiketli görüntü veri seti üzerinden model eğitebilen ve eğitilen modeli tüketerek tekli veya klasör bazlı toplu görüntü sınıflandırması yapabilen nesne yönelimli bir \*\*Görüntü Sınıflandırma Uygulamasıdır\*\*.

# 

# \## Kullanılan Teknoloji ve Kütüphaneler

# 

# \- \*\*Programlama Dili:\*\* C#

# \- \*\*Arayüz Çatısı:\*\* Windows Forms (.NET 10.0)

# \- \*\*Makine Öğrenmesi \& Görüntü İşleme:\*\* `Microsoft.ML`, `Microsoft.ML.ImageAnalytics`, `System.Drawing.Common` (NuGet paketleri)

# \- \*\*Eğitim Ortamı:\*\* CPU tabanlı yerel eğitim (Windows 11, .NET 10.0, 3 kategori / 56 görsel, 48x48 piksel yeniden boyutlandırma, L2 normalizasyon ve `LbfgsMaximumEntropy` çok sınıflı sınıflandırıcı)

# 

# \## Uygulamanın Temel Özellikleri

# 

# \- \*\*Veri Modeli ve Tahmin Sonuç Sınıfları (`ImageData` \& `PredictionResult`):\*\* ML.NET giriş/çıkış şemaları (`ImageInput`, `ImagePrediction`) ile tahmin edilen etiket, en yüksek güven skoru ve tüm kategorilerin olasılık dağılımı (`CategoryScore`) nesne yönelimli olarak kapsüllenmiştir.

# \- \*\*Model Eğitim Servisi (`ModelTrainerService` Sınıfı):\*\* Alt klasörleri kategori isimlerinden (`Kedi`, `Kopek`, `Kus`) oluşan veri setini okuyarak %80 eğitim / %20 test ayrımı yapar, çevrimdışı görüntü işleme pipeline'ı ile modeli eğitir, doğrulama başarısını (`MicroAccuracy`) hesaplar ve modeli `.zip` formatında diske kaydeder.

# \- \*\*Görüntü Sınıflandırma Servisi (`ImageClassifierService` Sınıfı):\*\* Eğitilmiş `.zip` modelini yükleme (`LoadModel`), tekli görüntü tahmini (`PredictSingle`), alt klasörler dahil klasör bazlı toplu tahmin (`PredictBatch`) ve sonuçları `.txt` dosyasına aktarma (`ExportResultsToFile`) işlemlerini arayüzden bağımsız olarak yürütür.

# \- \*\*Asenkron Eğitim ve Hata Yönetimi (`async/await`):\*\* Eğitim sırasında arayüz donmalarını önlemek için `Task.Run` kullanılmış; eksik model, desteklenmeyen dosya uzantısı, boş/bozuk görüntü veya yetersiz veri seti durumları için kapsamlı `try-catch` hata kontrolleri eklenmiştir.

# 

# \## Ekran Görüntüleri

# 

# \### 1. Model Eğitimi ve Kedi Kategorisi Tahmin Görünümü

# !\[Kedi Kategorisi Tahmini](ekran1.png)

# 

# \### 2. Kuş Kategorisi Tahmini ve Güven Skorları Dağılımı

# !\[Kuş Kategorisi Tahmini](ekran2.png)

# 

# \### 3. Köpek Kategorisi Tahmini ve Kayıt Tablosu Görünümü

# !\[Köpek Kategorisi Tahmini](ekran3.png)

# 

# \### 4. Klasör Bazlı Toplu Tahmin ve Raporlama Görünümü (56 Görsel)

# !\[Klasör Bazlı Toplu Tahmin](ekran4.png)

# 

# \## Bilinen Sınırlamalar ve Geliştirme Notları

# 

# \- Çevrimdışı ortam uyumluluğu sağlamak amacıyla piksel tabanlı klasik ML.NET özellik çıkarımı ve `LbfgsMaximumEntropy` algoritması tercih edilmiştir; bu nedenle küçük boyutlu veri setlerinde benzer arka plan renklerine sahip nesnelerde yanılma payı oluşabilmektedir.

# \- İlerleyen sürümlerde daha yüksek sınıflandırma başarısı için derin öğrenme tabanlı Transfer Learning (`ResNetV2` / `MobileNetV2`) mimarisine geçilebilir ve karmaşıklık matrisi (Confusion Matrix) görselleştirmesi eklenebilir.

# 

# \## Kurulum ve Çalıştırma Adımları

# 

# 1\. \*\*Depoyu Bilgisayarınıza İndirin (Clone):\*\*

# &#x20;  - Terminal veya PowerShell üzerinde `git clone https://github.com/eknchayru403-afk/YMH219-ImageClassifier.git` komutunu çalıştırın.

# &#x20;  - Alternatif olarak GitHub sayfasında sağ üstteki \*\*Code\*\* -> \*\*Download ZIP\*\* seçeneğiyle projeyi arşiv olarak indirip klasöre çıkartın.

# 

# 2\. \*\*Visual Studio ile Açın:\*\*

# &#x20;  - İndirdiğiniz klasörün içindeki çözüm (`.slnx` / `.sln`) veya proje (`.csproj`) dosyasına çift tıklayarak projeyi \*\*Visual Studio 2026\*\* (.NET 10.0) ile açın.

# 

# 3\. \*\*Projeyi Derleyin:\*\*

# &#x20;  - NuGet paketlerinin (`Microsoft.ML`, `Microsoft.ML.ImageAnalytics`, `System.Drawing.Common`) otomatik geri yüklendiğinden emin olun.

# &#x20;  - Üst menüden \*\*Derle -> Çözümü Derle\*\* (`Ctrl + Shift + B`) seçeneğiyle projenin hatasız derlendiğini doğrulayın.

# 

# 4\. \*\*Uygulamayı Başlatın:\*\*

# &#x20;  - \*\*F5\*\* tuşu ile uygulamayı çalıştırın; \*\*Veri Setinden Model Eğit\*\* butonunu kullanarak kategori klasörlerini içeren veri setini seçip modelinizi eğitin veya \*\*Hazır Model Yükle (.zip)\*\* butonuyla proje dizinindeki `trained\_model.zip` dosyasını yükleyerek \*\*Görüntü Seç\*\* ve \*\*Tahmin Et\*\* adımlarıyla sınıflandırma yapın.

