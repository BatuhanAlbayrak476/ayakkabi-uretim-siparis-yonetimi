using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BotUretmeDeneme
{
    public partial class Form1 : Form
    {
        // ✔ Sunucu adını kendi bilgisayarına (LAPTOP-0SMOQ4R3\SQLEXPRESS) göre güncelledim
        // ✔ Veritabanı adını SSMS'deki "AyakkabiDB" olarak ayarladım
        private string connectionString = @"Server=LAPTOP-0SMOQ4R3\SQLEXPRESS;Database=AyakkabiDB;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ModelGetir();
            Temizle();
        }

        // ---------------- SQL'DEN MODELLERİ ÇEK ----------------
        private void ModelGetir()
        {
            try
            {
                cmbModel.Items.Clear();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM AyakkabiModelleri", con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        cmbModel.Items.Add(new AyakkabiModeli
                        {
                            ModelAdi = dr["ModelAdi"].ToString(),
                            DeriM2 = Convert.ToDouble(dr["DeriM2"]),
                            YapimDakika = Convert.ToInt32(dr["YapimDakika"])
                        });
                    }
                }
                cmbModel.DisplayMember = "ModelAdi";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası! Lütfen SQL Server'ın çalıştığından emin olun.\n\nDetay: " + ex.Message);
            }
        }

        // ---------------- MODEL SEÇİLDİĞİNDE TEXTBOXLARI DOLDUR ----------------
        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModel.SelectedItem is AyakkabiModeli m)
            {
                txtDeriM2.Text = m.DeriM2.ToString();
                txtDakika.Text = m.YapimDakika.ToString();
            }
        }

        // ---------------- HESAPLAMA YAP VE SQL'E KAYDET ----------------
        private void btnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                // Form girişlerini kontrol et
                if (string.IsNullOrEmpty(txtSiparis.Text) || cmbModel.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen bir model seçin ve sipariş adedi girin!");
                    return;
                }

                int siparis = int.Parse(txtSiparis.Text);
                int dakika = int.Parse(txtDakika.Text);
                double deri = double.Parse(txtDeriM2.Text);

                DateTime teslim = dtpBaslangic.Value;
                DateTime bitis = teslim.AddDays(-14); // Üretim bitiş tarihi

                // İş günü hesaplama (Pazar günleri hariç)
                int isGunu = 0;
                DateTime temp = DateTime.Now;

                while (temp < bitis)
                {
                    temp = temp.AddDays(1);
                    if (temp.DayOfWeek != DayOfWeek.Sunday)
                        isGunu++;
                }

                if (isGunu <= 0)
                {
                    MessageBox.Show("Teslimat tarihi üretim süresi (14 gün öncesi) için çok yakın!");
                    return;
                }

                // Kapasite ve İşçi Hesaplama
                double kisiBasinaGunlukUretim = 480.0 / dakika;
                double gunlukHedeflenenUretim = (double)siparis / isGunu;
                int gerekenIsci = (int)Math.Ceiling(gunlukHedeflenenUretim / kisiBasinaGunlukUretim);

                // Sonuçları Ekrana Yazdır
                txtCalisan.Text = gerekenIsci.ToString();
                lblSonucDeri.Text = (siparis * deri) + " m²";
                lblSonucTaban.Text = (siparis * 2) + " Adet";
                lblSonucIplik.Text = (siparis * 10) + " Metre";
                lblSonucEtiket.Text = (siparis * 2) + " Adet";
                lblSonucBitis.Text = bitis.ToShortDateString();

                // ---------------- SQL'E KAYDET ----------------
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"INSERT INTO Siparisler 
                                   (ModelAdi, SiparisAdedi, GerekliIsci, ToplamDeri, Tarih) 
                                   VALUES 
                                   (@ModelAdi, @SiparisAdedi, @GerekliIsci, @ToplamDeri, @Tarih)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ModelAdi", cmbModel.Text);
                    cmd.Parameters.AddWithValue("@SiparisAdedi", siparis);
                    cmd.Parameters.AddWithValue("@GerekliIsci", gerekenIsci);
                    cmd.Parameters.AddWithValue("@ToplamDeri", siparis * deri);
                    cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Planlama başarıyla yapıldı ve Siparisler tablosuna kaydedildi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında hata oluştu: " + ex.Message);
            }
        }

        // ---------------- FORM TEMİZLEME ----------------
        private void Temizle()
        {
            lblSonucDeri.Text = "-";
            lblSonucTaban.Text = "-";
            lblSonucIplik.Text = "-";
            lblSonucEtiket.Text = "-";
            lblSonucBitis.Text = "--.--.----";
            txtSiparis.Clear();
            txtCalisan.Clear();
        }
    }

    // ---------------- MODEL SINIFI ----------------
    // Projedeki diğer AyakkabiModeli.cs dosyasını silip sadece buradakini kullanabilirsin
    public class AyakkabiModeli
    {
        public string ModelAdi { get; set; }
        public double DeriM2 { get; set; }
        public int YapimDakika { get; set; }

        public override string ToString()
        {
            return ModelAdi;
        }
    }
}