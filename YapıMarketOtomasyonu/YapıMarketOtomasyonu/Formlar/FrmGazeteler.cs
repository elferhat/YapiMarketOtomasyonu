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
    public partial class FrmGazeteler : Form
    {
        public FrmGazeteler()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate("https://www.hurriyet.com.tr/");
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate(" https://www.milliyet.com.tr/");
       
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate("   https://www.sozcu.com.tr/");
      

        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate("  https://www.sozcu.com.tr/");
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate(" https://www.fanatik.com.tr/");
        }
    }
}
