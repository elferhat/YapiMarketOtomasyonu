using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YapıMarketOtomasyonu.Formlar
{
    public partial class Kullaniciİslemleri : Form
    {
        public Kullaniciİslemleri()
        {
            InitializeComponent();
        }
       
      
        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            Formlar.SifreGuncelle fr = new SifreGuncelle();
            fr.Show();
            this.Hide();
        }

        private void BtnCikisKİ_Click(object sender, EventArgs e)
        {

            this.Close();
            this.Dispose();
            Formlar.FrmAnaSayfa fr = new FrmAnaSayfa();
            fr.Show();

        }

        private void BtnYeniKayit_Click(object sender, EventArgs e)
        {
            Formlar.YeniKullaniciKayit fr4 = new YeniKullaniciKayit();
            fr4.Show();
            this.Hide();
        }

        private void BtnKullaniciSil_Click(object sender, EventArgs e)
        {
            Formlar.Sil fr = new Sil();
            fr.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Kullaniciİslemleri_Load(object sender, EventArgs e)
        {

        }
    }
}
