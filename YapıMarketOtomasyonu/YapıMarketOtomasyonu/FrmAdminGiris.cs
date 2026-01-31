using DevExpress.XtraEditors;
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
using DevExpress.XtraEditors.DXErrorProvider;

namespace YapıMarketOtomasyonu
{
    public partial class FrmAdminGiris : Form
    {
        public FrmAdminGiris()
        {
            InitializeComponent();
            Init_Data();
        }

        private void Init_Data()
        {
            if(Properties.Settings.Default.KullaniciAdi!=string.Empty)
            {
                if(Properties.Settings.Default.BeniHatirla == true)
                {
                    TxtKullaniciAdi.Text = Properties.Settings.Default.KullaniciAdi;
                    TxtSifre.Text = Properties.Settings.Default.Sifre;
                    BeniHatirla.Checked = true;
                }
                else
                {
                    TxtKullaniciAdi.Text = Properties.Settings.Default.KullaniciAdi;
                }
            }
        }
        private void Save_Data()
        {
            if(BeniHatirla.Checked)
            {
                Properties.Settings.Default.KullaniciAdi = TxtKullaniciAdi.Text;
                Properties.Settings.Default.Sifre = TxtSifre.Text;
                Properties.Settings.Default.BeniHatirla = true;
                Properties.Settings.Default.Save();

            }
            else
            {
                Properties.Settings.Default.KullaniciAdi ="";
                Properties.Settings.Default.Sifre ="";
                Properties.Settings.Default.BeniHatirla = false;
                Properties.Settings.Default.Save();

            }
        }



        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");


        private void BtnGirisYap_Click(object sender, EventArgs e)
        {
            if(TxtKullaniciAdi.Text !="" && TxtSifre.Text !="")
            {
                string k_adi = TxtKullaniciAdi.Text;
                string sifre = TxtSifre.Text;
                bool kontrol = false;
                baglanti.Open();
                SqlCommand komut = new SqlCommand("Select * from AdminGiris", baglanti);
                SqlDataReader dr = komut.ExecuteReader();

                while (dr.Read())
                {
                    if (k_adi == dr["KullaniciAdi"].ToString().Trim() && sifre == dr["Sifre"].ToString().Trim())
                    {
                        kontrol = true;
                        break;
                    }
                    else
                    {
                        kontrol = false;
                    }
                }

                if (kontrol == true)
                {

                    Save_Data();
                    Formlar.FrmAnaSayfa fr = new Formlar.FrmAnaSayfa();

                    fr.Show();
                    this.Hide();



                }
                else
                {
                    MessageBox.Show("Kullanıcı Adı Veya Şifre Yanlış","HATA");
                }

                baglanti.Close();
            }
            else if(TxtKullaniciAdi.Text == "" && TxtSifre.Text != "")
            {
                MessageBox.Show("Kullanıcı adı alanı boş geçilemez", "HATA",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else if (TxtSifre.Text == "" && TxtKullaniciAdi.Text != "")
            {
                MessageBox.Show("Şifre alanı adı boş geçilemez", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (TxtKullaniciAdi.Text == "" && TxtSifre.Text == "")
            {
                MessageBox.Show("Lütfen İlgili Alanları Doldurunuz", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void TxtKullaniciAdi_Click(object sender, EventArgs e)
        {
            
        }

        private void TxtSifre_Click(object sender, EventArgs e)
        {
           
        }

        private void FrmAdminGiris_Load(object sender, EventArgs e)
        {
            //TxtSifre.PasswordChar="*";
        }

        private void FrmAdminGiris_MinimumSizeChanged(object sender, EventArgs e)
        {

        }

      

        

        private void label1_Click(object sender, EventArgs e)
        {
            Formlar.SifremiUnuttum fr5 = new Formlar.SifremiUnuttum();
            fr5.Show();
            this.Hide();
        }

        private void Cikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TxtKullaniciAdi_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void TxtSifre_EditValueChanged(object sender, EventArgs e)
        {
           
        }


       

       
        private void BtnGoster_Click_1(object sender, EventArgs e)
        {
            if (TxtSifre.Properties.UseSystemPasswordChar == true)
            {
                BtnGizle.BringToFront();
                TxtSifre.Properties.UseSystemPasswordChar = false;
            }
        }

        private void BtnGizle_Click(object sender, EventArgs e)
        {
            if (TxtSifre.Properties.UseSystemPasswordChar == false)
            {
                BtnGoster.BringToFront();
                TxtSifre.Properties.UseSystemPasswordChar = true;
            }
        }

        private void TxtKullaniciAdi_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void BeniHatirla_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
