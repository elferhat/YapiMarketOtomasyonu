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
    public partial class FrmYeniMüsteri : Form
    {
        public FrmYeniMüsteri()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-70KTNUA\SQLEXPRESS;Initial Catalog=ardiye;Integrated Security=True");

        void verileriGoster()
        {
            listView1.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select *from MEkle", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while(oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["MüsteriID"].ToString();
                ekle.SubItems.Add(oku["Adi"].ToString());
                ekle.SubItems.Add(oku["Soyadi"].ToString());
                ekle.SubItems.Add(oku["Cinsiyet"].ToString());
                ekle.SubItems.Add(oku["Telefon"].ToString());
                ekle.SubItems.Add(oku["Mail"].ToString());
                ekle.SubItems.Add(oku["KayitTarihi"].ToString());

                listView1.Items.Add(ekle);
            }
            baglanti.Close();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into MEkle (Adi,Soyadi,Cinsiyet,Telefon,Mail,KayitTarihi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "','"+comboBoxEdit1.Text+"','"+MskTxtTelefon.Text+"','"+TxtMail.Text+"','"+DtKayitTarihi.Value.ToString("yyyy-MM-dd") +"')",baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            XtraMessageBox.Show("Yeni Müşteri Kaydı Başarılı bir şekilde gerçekleştirildi","Bilgi");
            verileriGoster();
        }

        

        private void FrmYeniMüsteri_Load(object sender, EventArgs e)
        {
            timer1.Start();
            // TODO: This line of code loads data into the 'ardiyeDataSet1.MEkle' table. You can move, or remove it, as needed.
           
            // TODO: This line of code loads data into the 'ardiyeDataSet.AdminGiris' table. You can move, or remove it, as needed.
          

        }

        private void gridControl1_Click_1(object sender, EventArgs e)
        {

        }

        private void BtnListele_Click(object sender, EventArgs e)
        {
            verileriGoster();
        }

        private void gridControl1_FocusedViewChanged(object sender, DevExpress.XtraGrid.ViewFocusEventArgs e)
        {
            
        }
        int id = 0;
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            id = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
            TxtAdi.Text = listView1.SelectedItems[0].SubItems[1].Text;
            TxtSoyadi.Text = listView1.SelectedItems[0].SubItems[2].Text;
            comboBoxEdit1.Text = listView1.SelectedItems[0].SubItems[3].Text;
            MskTxtTelefon.Text = listView1.SelectedItems[0].SubItems[4].Text;
            TxtMail.Text = listView1.SelectedItems[0].SubItems[5].Text;
            DtKayitTarihi.Text = listView1.SelectedItems[0].SubItems[6].Text;

        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update  MEkle set Adi='" + TxtAdi.Text.ToString().Trim() + "',Soyadi='" + TxtSoyadi.Text.ToString().Trim() + "',Cinsiyet='" + comboBoxEdit1.Text.ToString().Trim() + "',Telefon='" + MskTxtTelefon.Text.ToString().Trim() + "',Mail='" + TxtMail.Text.ToString().Trim() + "',KayitTarihi='" +DtKayitTarihi.Value.ToString("yyyy-MM-dd") + "' where MüsteriID=" + id + "", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            verileriGoster();
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from MEkle where MüsteriID='" + id + "'", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            verileriGoster();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            foreach (Control item in groupControl1.Controls) if (item is TextEdit) item.Text = "";
            foreach (Control item in groupControl1.Controls) if (item is ComboBoxEdit) item.Text = "";
            foreach (Control item in groupControl1.Controls) if (item is MaskedTextBox) item.Text = "";
            foreach (Control item in groupControl1.Controls) if (item is DateTimePicker) item.Text = "";

        }

        private void Cikisss_Click(object sender, EventArgs e)
        {
            this.Close();
            Formlar.FrmAnaSayfa fr = new FrmAnaSayfa();
            fr.Show();
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {

            listView1.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select *from MEkle where Adi like '%"+textEditAra.Text+"%'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["MüsteriID"].ToString();
                ekle.SubItems.Add(oku["Adi"].ToString());
                ekle.SubItems.Add(oku["Soyadi"].ToString());
                ekle.SubItems.Add(oku["Cinsiyet"].ToString());
                ekle.SubItems.Add(oku["Telefon"].ToString());
                ekle.SubItems.Add(oku["Mail"].ToString());
                ekle.SubItems.Add(oku["KayitTarihi"].ToString());

                listView1.Items.Add(ekle);
            }
            baglanti.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToLongDateString();
            label2.Text = DateTime.Now.ToLongTimeString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DtKayitTarihi_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}

