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
    public partial class BoyaSatis : Form
    {
        public BoyaSatis()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");

       
        private void filliboya_TextChanged(object sender, EventArgs e)
        {
           

        }
       

        void fiyatlar(Label a,Label b,Label c)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from boyalar where Marka='" + a.Text + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                b.Text = oku["Fiyat"].ToString().Trim();
                c.Text = oku["adet"].ToString().Trim();
            }
            baglanti.Close();

        }
       
        void verileriGoster()
        {

            listView1.Items.Clear();
            baglanti.Open();
            SqlCommand komut5= new SqlCommand("Select *from fis", baglanti);
            SqlDataReader oku5 = komut5.ExecuteReader();
            while (oku5.Read())
            {
                
                
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku5["SatilanUrun"].ToString();
                ekle.SubItems.Add(oku5["Fiyati"].ToString());
                ekle.SubItems.Add(oku5["Tarih"].ToString());
                ekle.SubItems.Add(oku5["Saat"].ToString());
                listView1.Items.Add(ekle);
               
            }
            baglanti.Close();
          
        }
       public  void kasaa()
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
        public void adetazalma(Label a, Label b)
        {
            int adet = 0;
            int yeni = 0;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from boyalar where Marka='" + a.Text + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                adet = Convert.ToInt32(oku["Adet"].ToString().Trim());
                if (adet > 0)
                {
                    yeni = (Convert.ToInt32(oku["Adet"].ToString().Trim()) - 1);
                    baglanti.Close();
                    baglanti.Open();
                    komut = new SqlCommand("update boyalar set Adet='" + yeni + "' where Marka='" + a.Text.ToString() + "'", baglanti);
                    komut.ExecuteNonQuery();
                    baglanti.Close();
                    b.Text = yeni.ToString();
                }

                else
                {
                    b.Text = "0";
                }


            }

        }
        void metot(Label a,Label b)
        {
            int fiyat = 0;
            int yeni = 0;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from boyalar where Marka='" +a.Text+ "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read()==true)
            {
                
                if(Convert.ToInt32(oku["Adet"].ToString().Trim()) > 0)
                {
                  
                    
                    kasa.Text= (Convert.ToInt32(kasa.Text) + Convert.ToInt32(oku["Fiyat"].ToString().Trim())).ToString();
                    
                    
                    fiyat = Convert.ToInt32(oku["Fiyat"].ToString().Trim());
                    yeni = (Convert.ToInt32(oku["Adet"].ToString().Trim()) - 1);

                    baglanti.Close();
                    baglanti.Open();
                    komut = new SqlCommand("update boyalar set Adet='" + yeni + "' where Marka='" + a.Text.ToString() + "'", baglanti);
                    komut.ExecuteNonQuery();
                    baglanti.Close();
                    b.Text = yeni.ToString();
                    baglanti.Open();
                    
                   
                    komut = new SqlCommand("insert into fis (SatilanUrun,Fiyati,Tarih,Saat) values('" + a.Text + "','" + fiyat.ToString() + "','" + labelll1.Text + "','" + labelll2.Text + "')", baglanti);
                    komut.ExecuteNonQuery();
                    baglanti.Close();
                    MessageBox.Show("Ürün Satıldı");
                }
                else
                {
                    MessageBox.Show("Depoda Satın Alınmak İstenilen Üründen Kalmamış");

                }
              
            }
            baglanti.Close();
        }
        
        public void filli_Click(object sender, EventArgs e)
        {
           
            metot(labelFilli,kalanfilli);
            kasaa();
            verileriGoster();
            
        }

        private void Polisan_Click(object sender, EventArgs e)
        {
           
            metot(lblPolisan,kalanpoli);
            kasaa();
            verileriGoster();
        }
        private void Marshall_Click(object sender, EventArgs e)
        {
            metot(labelMarshall,kalanmars);
            kasaa();
            verileriGoster();
        }

        private void Yalaz_Click(object sender, EventArgs e)
        {
            metot(labelYalaz,kalanyalaz);
            kasaa();
           verileriGoster();
        }

        private void Dyo_Click(object sender, EventArgs e)
        {
            metot(labelDyo,kalandyo);
            kasaa();
            verileriGoster();
        }

        private void Casatı_Click(object sender, EventArgs e)
        {
            metot(labelCasatı,kalancasat);
            kasaa();
            verileriGoster();
        }

        private void Permolit_Click(object sender, EventArgs e)
        {
            metot(labelPermolit,kalanpermo);
            kasaa();
            verileriGoster();
        }

        private void Jotun_Click(object sender, EventArgs e)
        {
            metot(labelJotun,kalanjotun);
            kasaa();
            verileriGoster();
        }

        private void Fabel_Click(object sender, EventArgs e)
        {
            metot(labelFabel,kalanfab);
            kasaa();
           verileriGoster();
        }

        private void Pera_Click(object sender, EventArgs e)
        {
            metot(labelPera,kalanpera);
            kasaa();
             verileriGoster();
        }

        private void Tek_Click(object sender, EventArgs e)
        {
            metot(labelTek,kalantek);
            kasaa();
            verileriGoster();
        }

        private void Fawori_Click(object sender, EventArgs e)
        {
            metot(labelFawori,kalanfaw);
            kasaa();
            verileriGoster();
        }


        private void Satis_Load(object sender, EventArgs e)
        {
            timer1.Start();
            verileriGoster();
            fiyatlar(labelFilli,lblfil,kalanfilli);
            fiyatlar(labelMarshall, lblmars,kalanmars);
            fiyatlar(labelDyo, lblDyo, kalandyo);
            fiyatlar(labelPermolit, lblpermo,kalanpermo);
            fiyatlar(labelPera, lblpera,kalanpera);
            fiyatlar(labelTek, lbltek,kalantek);
            fiyatlar(labelJotun, lbljuton,kalanjotun);
            fiyatlar(labelFabel, lblfab,kalanfab);
            fiyatlar(labelFawori, lblfaw,kalanfaw);
            fiyatlar(labelCasatı, lblcasati,kalancasat);
            fiyatlar(labelYalaz, lblyalaz,kalanyalaz);
            fiyatlar(lblPolisan, lblpoli,kalanpoli);

            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from kasa where kim='" + "ferhat" + "'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                kasa.Text = oku["kasa"].ToString().Trim();
            }
            baglanti.Close();
           
        }

       
        
       

        

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
       

        private void labelTek_Click(object sender, EventArgs e)
        {

        }

        

        private void simpleButton1_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelll1.Text = DateTime.Now.ToLongDateString();
            labelll2.Text = DateTime.Now.ToLongTimeString();
        }

        private void BtnCikis2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Formlar.Satislar fr = new Satislar();
            fr.Show();
        }
    }
}
