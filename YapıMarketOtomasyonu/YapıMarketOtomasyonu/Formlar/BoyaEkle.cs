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
    public partial class BoyaEkle : Form
    {
        public BoyaEkle()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");

        void fiyatlar(Label a, Label b, Label c)
        {
            int alis = 0;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from boyalar where Marka='" + a.Text + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                alis = (Convert.ToInt32(oku["Fiyat"].ToString().Trim())*80)/100;
                b.Text = alis.ToString(); ;
                c.Text = oku["adet"].ToString().Trim();
            }
            baglanti.Close();

        }

        public void kasaa()
        {
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("select * from kasa where kim='" + "ferhat" + "'", baglanti);
            SqlDataReader oku = komut3.ExecuteReader();
            if (oku.Read() == true)
            {

                baglanti.Close();

                baglanti.Open();

                komut3 = new SqlCommand("update kasa set kasa='" + kasa.Text.ToString() + "'", baglanti);
                komut3.ExecuteNonQuery();


                baglanti.Close();
            }
            baglanti.Close();


        }
        void metot(Label a, Label b)
        {
            int alisFiyati = 0;
            int yeni = 0;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from boyalar where Marka='" + a.Text + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                alisFiyati = (Convert.ToInt32(oku["Fiyat"].ToString().Trim()) * 80) / 100;
                if (Convert.ToInt32(kasa.Text)>= alisFiyati)
                {
                   
                    kasa.Text = (Convert.ToInt32(kasa.Text) - alisFiyati).ToString();

                    yeni = (Convert.ToInt32(oku["Adet"].ToString().Trim()) + 1);

                    baglanti.Close();
                    baglanti.Open();
                    komut = new SqlCommand("update boyalar set Adet='" + yeni + "' where Marka='" + a.Text.ToString() + "'", baglanti);
                    komut.ExecuteNonQuery();
                    baglanti.Close();
                    b.Text = yeni.ToString();
                    MessageBox.Show("Ürün Stoklara Eklendi");
                    baglanti.Open();
                }
               else
                {
                    MessageBox.Show("Kasada Bu Ürünü Alacak Yeterli Para Yok");
                }
                
            }
            baglanti.Close();
        }

        private void Polisan_Click(object sender, EventArgs e)
        {
            metot(lblPolisan, kalanpoli);
            kasaa();

        }

        private void Marshall_Click(object sender, EventArgs e)
        {
            metot(labelMarshall, kalanmars);
            kasaa();

        }

        private void Yalaz_Click(object sender, EventArgs e)
        {
            metot(labelYalaz, kalanyalaz);
            kasaa();

        }

        private void Dyo_Click(object sender, EventArgs e)
        {
            metot(labelDyo, kalandyo);
            kasaa();

        }

        private void Casatı_Click(object sender, EventArgs e)
        {
            metot(labelCasatı, kalancas);
            kasaa();

        }

        private void Fabel_Click(object sender, EventArgs e)
        {
            metot(labelFabel, kalanfab);
            kasaa();

        }

        private void Tek_Click(object sender, EventArgs e)
        {
            metot(labelTek, kalantek);
            kasaa();

        }

        private void Permolit_Click(object sender, EventArgs e)
        {
            metot(labelPermolit, kalanpermo);
            kasaa();

        }

        private void BoyaEkle_Load(object sender, EventArgs e)
        {
            timer1.Start();
            fiyatlar(labelFilli,lblfil, kalanfilli);
            fiyatlar(labelPera, lblpera, kalanpera);
            fiyatlar(labelDyo, lblDyo, kalandyo);
            fiyatlar(labelPermolit, lblpermo, kalanpermo);
            fiyatlar(labelFawori, lblfaw, kalanfaw);
            fiyatlar(labelJotun, lbljuton, kalanjotun);
            fiyatlar(labelMarshall, lblmars, kalanmars);
            fiyatlar(lblPolisan, lblpoli, kalanpoli);
            fiyatlar(labelTek, lbltek, kalantek);
            fiyatlar(labelYalaz, lblyalaz, kalanyalaz);
            fiyatlar(labelFabel, lblfab, kalanfab);
            fiyatlar(labelCasatı, lblcas, kalancas);

            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from kasa where kim='" + "ferhat" + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                kasa.Text = oku["kasa"].ToString().Trim();
            }
            baglanti.Close();
        }

        private void filli_Click(object sender, EventArgs e)
        {
            metot(labelFilli, kalanfilli);
            kasaa();
            
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void Pera_Click(object sender, EventArgs e)
        {
            metot(labelPera, kalanpera);
            kasaa();

        }

        private void Jotun_Click(object sender, EventArgs e)
        {
            metot(labelJotun, kalanjotun);
            kasaa();

        }

        private void Fawori_Click(object sender, EventArgs e)
        {
            metot(labelFawori, kalanfaw);
            kasaa();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            label4.Text = DateTime.Now.ToLongDateString();
            label8.Text = DateTime.Now.ToLongTimeString();
        }

        private void BtnCikis2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Formlar.Urunler fr = new Urunler();
            fr.Show();
        }
    }
}
