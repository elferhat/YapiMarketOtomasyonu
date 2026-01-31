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
    public partial class baglayicilarEkle : Form
    {
        public baglayicilarEkle()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");

        void fiyatlar(Label a, Label b, Label c)
        {
            int alis = 0;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from baglayicilar where Marka='" + a.Text + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                alis = (Convert.ToInt32(oku["Fiyat"].ToString().Trim()) * 80) / 100;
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
            SqlCommand komut = new SqlCommand("select * from baglayicilar where Marka='" + a.Text + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                alisFiyati = (Convert.ToInt32(oku["Fiyat"].ToString().Trim()) * 80) / 100;
                if (Convert.ToInt32(kasa.Text) >= alisFiyati)
                {

                    kasa.Text = (Convert.ToInt32(kasa.Text) - alisFiyati).ToString();

                    yeni = (Convert.ToInt32(oku["Adet"].ToString().Trim()) + 1);

                    baglanti.Close();
                    baglanti.Open();
                    komut = new SqlCommand("update baglayicilar set Adet='" + yeni + "' where Marka='" + a.Text.ToString() + "'", baglanti);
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


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void baglayicilar_Load(object sender, EventArgs e)
        {
            timer1.Start();
            fiyatlar(labelcimento, lblcimento, kalancimen);
            fiyatlar(labelsaten, lblsaten, kalansaten);
            fiyatlar(labelkirec, lblkirec, kalankirec);
            fiyatlar(labelkalekim, lblkale, kalankale);
            fiyatlar(labelyap, lblyap, kalanyap);
            fiyatlar(labelsiva, lblsiva, kalansiva);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from kasa where kim='" + "ferhat" + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                kasa.Text = oku["kasa"].ToString().Trim();
            }
            baglanti.Close();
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

        private void Cimento_Click(object sender, EventArgs e)
        {
            metot(labelcimento, kalancimen);
            kasaa();
        }

        private void Saten_Click(object sender, EventArgs e)
        {
            metot(labelsaten, kalansaten);
            kasaa();
        }

        private void Kirec_Click(object sender, EventArgs e)
        {
            metot(labelkirec, kalankirec);
            kasaa();
        }

        private void Kalekim_Click(object sender, EventArgs e)
        {
            metot(labelkalekim, kalankale);
            kasaa();
        }

        private void Siva_Click(object sender, EventArgs e)
        {
            metot(labelsiva, kalansiva);
            kasaa();
        }

        private void Yapisitirici_Click(object sender, EventArgs e)
        {
            metot(labelyap, kalanyap);
            kasaa();
        }
    }
}
