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
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
        }

        private void Kullaniciİslemleri_Click(object sender, EventArgs e)
        {
            Formlar.Kullaniciİslemleri fr = new Kullaniciİslemleri();
            fr.Show();
            this.Hide();
            
        }

        private void simpleButton7_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void Müsteriİslemleri_Click(object sender, EventArgs e)
        {
            Formlar.FrmYeniMüsteri fr = new FrmYeniMüsteri();
            fr.Show();
            this.Hide();
        }

        private void simpleButton8_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("Calc.Exe");
        }

        private void Urunler_Click(object sender, EventArgs e)
        {
            this.Hide();
            Formlar.Urunler fr = new Urunler();
            fr.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Text = DateTime.Now.ToLongDateString();
            label3.Text = DateTime.Now.ToLongTimeString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Kasaİslemleri_Click(object sender, EventArgs e)
        {
            this.Hide();
            Formlar.Satislar fr = new Satislar();
            fr.Show();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bu Proje Ferhat ELTAŞ Tarafından Yapılmıştır");
        }
    }
}
