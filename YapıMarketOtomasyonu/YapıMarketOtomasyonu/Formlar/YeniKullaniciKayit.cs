using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace YapıMarketOtomasyonu.Formlar
{
    public partial class YeniKullaniciKayit : Form
    {
        public YeniKullaniciKayit()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");
       

        void YeniKullanici(TextBox adsoyad, TextBox Kullaniciad,TextBox sifre,TextBox sifreTekrar, ComboBox soru, TextBox cevap,GroupBox grup)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from AdminGiris", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            Boolean kontrol = true;
            while (oku.Read() == true)
            {
                if(Kullaniciad.Text ==  oku["KullaniciAdi"].ToString().Trim())
                {

                    kontrol = false;
                  

                }
                
            }
            baglanti.Close();
            if (kontrol == true)
            {
                
                if (sifre.Text == sifreTekrar.Text)
                {
                    
                    baglanti.Open();
                    komut = new SqlCommand();
                    komut.Connection = baglanti;
                    komut.CommandText = "insert into AdminGiris values('" + adsoyad.Text + "','" + Kullaniciad.Text + "','" + sifre.Text + "','" + soru.Text + "','" + cevap.Text + "')";
                    komut.ExecuteNonQuery();
                    baglanti.Close();
                    MessageBox.Show("Yeni Kullanıcı Kaydı Başarılı Bir Şekilde Oluşturuldu");
                    foreach (Control item in grup.Controls) if (item is TextBox) item.Text = "";
                    foreach (Control item in grup.Controls) if (item is ComboBox) item.Text = "";
                }
                else
                {
                    MessageBox.Show("Şifreler Uyuşmuyor", "Hata");
                }
            }
            else if(kontrol == false)
            {
                MessageBox.Show("Bu kullanıcıadı  Daha Önce Kullanıldı", "Hata");
            }


            baglanti.Close();

        }
        

        private void BtnEkle_Click_1(object sender, EventArgs e)
        {
            YeniKullanici(TxtAdSoyad, TxtKullaniciAd, TxtSifre, TxtSifreTekrar, comboSoru, TxtCevap, groupBoxYeni);
        }

        private void BtnCikis4_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Formlar.Kullaniciİslemleri fr = new Kullaniciİslemleri();
            fr.Show();
        }

        private void TxtKullaniciAd_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
