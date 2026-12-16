# ayakkabi-uretim-siparis-yonetimi

# Ayakkabı Üretim ve Sipariş Yönetimi (`BotUretmeDeneme`)

C# Windows Forms ve Microsoft SQL Server (`AyakkabiDB`) kullanılarak geliştirilmiş üretim planlama ve sipariş takip masaüstü uygulamasıdır.

## Özellikler
- **Model Yönetimi:** SQL Server'daki `AyakkabiModelleri` tablosundan modelleri çekip seçilen modele göre birim deri (`m²`) ve yapım süresi (`dakika`) bilgilerini getirme.
- **Üretim ve İş Günü Hesaplama:** Teslim tarihinden 14 gün öncesini üretim bitiş hedefi olarak belirleme, pazar günleri hariç iş günü sayısını hesaplama ve 480 dakikalık günlük çalışma kapasitesi üzerinden gereken işçi sayısını (`Math.Ceiling`) hesaplama.
- **Malzeme İhtiyacı ve Kayıt:** Sipariş adedine göre deri (`m²`), taban (`adet`), iplik (`metre`) ve etiket (`adet`) ihtiyaçlarını hesaplama ve sipariş kayıtlarını parametreli sorgularla `Siparisler` tablosuna kaydetme.

## Kullanılan Teknolojiler
- C#, Windows Forms
- Microsoft SQL Server, T-SQL, ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`)
- Visual Studio, SQL Server Management Studio (SSMS)
