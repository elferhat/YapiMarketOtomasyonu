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
using DevExpress.XtraEditors;

namespace YapıMarketOtomasyonu.Formlar
{
    public partial class Sil : Form
    {
        public Sil()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");

        void arama()
        {

            baglanti.Open();
            SqlCommand komut = new SqlCommand("select *from AdminGiris where KullaniciAdi='"+TxtKullaniciAdi3+"'", baglanti);
            SqlDataReader read;
            read = komut.ExecuteReader();
            Boolean kontrol = true;
            if(read.Read() == true)
            {
                if (TxtSifre3.Text != read["Sifre"].ToString().Trim())
                {
  
                    MessageBox.Show("Girdiğiniz bilgiler ile ilgili hiçbir kullanıcı bulunamadı", "HATA");
                    kontrol = false;

                }
            }
            baglanti.Close();

            if (kontrol == true)
            {
                baglanti.Open();
                komut = new SqlCommand("delete from AdminGiris where KullaniciAdi='" + TxtKullaniciAdi3.Text.ToString() + "'", baglanti);
                komut.ExecuteNonQuery();
                foreach (Control item in groupControl2.Controls) if (item is TextEdit) item.Text = "";
                MessageBox.Show("Kullanıcı Silindi");
                baglanti.Close();
            }
                
            


            baglanti.Close();
        }
        private void SilButtton_Click(object sender, EventArgs e)
        {
            arama();
        }

        private void Temizlee_Click(object sender, EventArgs e)
        {
            foreach (Control item in groupControl2.Controls) if (item is TextEdit) item.Text = "";
        }

        private void BtnCikis5_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Formlar.Kullaniciİslemleri fr = new Kullaniciİslemleri();
            fr.Show();
        }
    }
}
