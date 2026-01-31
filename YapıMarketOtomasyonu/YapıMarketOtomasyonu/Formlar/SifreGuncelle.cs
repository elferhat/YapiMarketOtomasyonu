using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using DevExpress.XtraEditors;

namespace YapıMarketOtomasyonu.Formlar
{
    public partial class SifreGuncelle : Form
    {
        public SifreGuncelle()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");

       
       
        
        void arama()
        {
            
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select *from AdminGiris where KullaniciAdi='"+TxtKullaniciAdi2.Text+"'", baglanti);
            SqlDataReader read;
            read = komut.ExecuteReader();
            if (read.Read() == true)
            {
                if (TxtSifre2.Text == read["Sifre"].ToString().Trim())
                {
                    baglanti.Close();
                    if(TxtYeni.Text == TxtYeniTekrar.Text)
                    {
                        baglanti.Open();
                        komut = new SqlCommand("update AdminGiris set KullaniciAdi='" + TxtKullaniciAdi2.Text.ToString() + "',Sifre='" + TxtYeni.Text.ToString() + "' where KullaniciAdi='" + TxtKullaniciAdi2.Text.ToString() + "'", baglanti);
                        komut.ExecuteNonQuery();
                        MessageBox.Show("Şifre Başarılı bir şekilde güncellendi");
                        FrmAdminGiris fr8 = new FrmAdminGiris();
                        fr8.Show();
                        this.Close();
                        this.Dispose();
                        baglanti.Close();
                       
                    }
                    else
                    {
                        MessageBox.Show("Yeni Şifreler uyumsuz","HATA");
                    }


                }
                else
                {
                    MessageBox.Show("Girdiğiniz bilgiler ile ilgili hiçbir kullanıcı bulunamadı", "HATA");
                }

            }

            baglanti.Close();
        }
        
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void SifreGuncelle_Load(object sender, EventArgs e)
        {
            
        }

        private void BtnCikis2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Formlar.Kullaniciİslemleri frt = new Kullaniciİslemleri();
            frt.Show();
        }

        private void TxtSifre2_EditValueChanged(object sender, EventArgs e)
        {

        }

       

        private void Temizlee_Click(object sender, EventArgs e)
        {
            //foreach (Control item in groupControl2.Controls) if (item is TextEdit ) item.Text = "";
            
        }



        private void BtnKullaniciBul_Click(object sender, EventArgs e)
        {
           
        }

        private void LblKullaniciAdi_Click(object sender, EventArgs e)
        {

        }

        private void SilButtton_Click(object sender, EventArgs e)
        {
            arama();
        }
    }
}
