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
    public partial class Satislar : Form
    {
        public Satislar()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Formlar.BoyaSatis fr = new BoyaSatis();
            fr.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Text = DateTime.Now.ToLongDateString();
            label3.Text = DateTime.Now.ToLongTimeString();
        }

        private void Satislar_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void BtnCikis2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Formlar.FrmAnaSayfa fr = new FrmAnaSayfa();
            fr.Show();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Formlar.baglayicilarSat fr = new baglayicilarSat();
            fr.Show();
        }
    }
}
