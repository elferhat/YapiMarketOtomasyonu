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
    public partial class SifremiUnuttum : Form
    {
        public SifremiUnuttum()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");

        void sifre(TextBox adsoyad,TextBox kullaniciadi,TextBox sifre, TextBox sifretekrar,ComboBox soru,TextBox cevap,GroupBox grup)
        {
            if(sifre.Text == sifretekrar.Text)
            {

                baglanti.Open();
                SqlCommand komut = new SqlCommand("select *from AdminGiris where KullaniciAdi='" + kullaniciadi.Text + "'", baglanti);
                SqlDataReader read;
                read = komut.ExecuteReader();
                if (read.Read() == true)
                {
                    if (soru.Text == read["Soru"].ToString() && cevap.Text == read["Cevap"].ToString())
                    {
                       
                        baglanti.Close();
                        baglanti.Open();
                        komut = new SqlCommand("update AdminGiris set AdiSoyadi='"+adsoyad.Text+"',Sifre='"+sifre.Text+"' where KullaniciAdi='"+kullaniciadi.Text+"'",baglanti);
                        komut.ExecuteNonQuery();
                        baglanti.Close();
                        MessageBox.Show("İşlem Başarılı");
                        foreach (Control item in grup.Controls) if (item is TextBox) item.Text = "";
                        foreach (Control item in grup.Controls) if (item is ComboBox) item.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı Adı hariç Diğer Bilgilerinizi Doğru Girdiğinizden Emin Olun", "HATA");
                    }

                }
                else
                {
                    MessageBox.Show("Yanlış Bilgiler Girdiniz, Lütfen Kontrol Ediniz", "HATA");
                }
                baglanti.Close();
            }
            else
            {
                MessageBox.Show("Şifreler Uyuşmuyor!", "HATA");
            }
           
        }
        private void BtnUnuttumEkle_Click(object sender, EventArgs e)
        {
            sifre(UnuttumAdSoyad, UnuttumKullanici, UnuttumSifre, UnuttumSTekrar, comboSoruUnuttum, UnuttumCevap, groupBoxUnuttum);
        }

        private void GiriseDon1_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmAdminGiris fr = new FrmAdminGiris();
            fr.Show();
        }
    }
}
