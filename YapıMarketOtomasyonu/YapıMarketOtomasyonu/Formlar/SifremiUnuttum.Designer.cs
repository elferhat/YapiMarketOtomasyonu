namespace YapıMarketOtomasyonu.Formlar
{
    partial class SifremiUnuttum
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxUnuttum = new System.Windows.Forms.GroupBox();
            this.UnuttumAdSoyad = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.BtnUnuttumEkle = new DevExpress.XtraEditors.SimpleButton();
            this.comboSoruUnuttum = new System.Windows.Forms.ComboBox();
            this.UnuttumCevap = new System.Windows.Forms.TextBox();
            this.UnuttumSTekrar = new System.Windows.Forms.TextBox();
            this.UnuttumSifre = new System.Windows.Forms.TextBox();
            this.UnuttumKullanici = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.GiriseDon1 = new DevExpress.XtraEditors.SimpleButton();
            this.groupBoxUnuttum.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxUnuttum
            // 
            this.groupBoxUnuttum.Controls.Add(this.GiriseDon1);
            this.groupBoxUnuttum.Controls.Add(this.UnuttumAdSoyad);
            this.groupBoxUnuttum.Controls.Add(this.label8);
            this.groupBoxUnuttum.Controls.Add(this.BtnUnuttumEkle);
            this.groupBoxUnuttum.Controls.Add(this.comboSoruUnuttum);
            this.groupBoxUnuttum.Controls.Add(this.UnuttumCevap);
            this.groupBoxUnuttum.Controls.Add(this.UnuttumSTekrar);
            this.groupBoxUnuttum.Controls.Add(this.UnuttumSifre);
            this.groupBoxUnuttum.Controls.Add(this.UnuttumKullanici);
            this.groupBoxUnuttum.Controls.Add(this.label6);
            this.groupBoxUnuttum.Controls.Add(this.label5);
            this.groupBoxUnuttum.Controls.Add(this.label3);
            this.groupBoxUnuttum.Controls.Add(this.label2);
            this.groupBoxUnuttum.Controls.Add(this.label1);
            this.groupBoxUnuttum.Location = new System.Drawing.Point(31, 44);
            this.groupBoxUnuttum.Name = "groupBoxUnuttum";
            this.groupBoxUnuttum.Size = new System.Drawing.Size(335, 343);
            this.groupBoxUnuttum.TabIndex = 19;
            this.groupBoxUnuttum.TabStop = false;
            this.groupBoxUnuttum.Text = "Şifremi Unuttum";
            // 
            // UnuttumAdSoyad
            // 
            this.UnuttumAdSoyad.Location = new System.Drawing.Point(108, 157);
            this.UnuttumAdSoyad.Name = "UnuttumAdSoyad";
            this.UnuttumAdSoyad.Size = new System.Drawing.Size(199, 22);
            this.UnuttumAdSoyad.TabIndex = 36;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 162);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 17);
            this.label8.TabIndex = 35;
            this.label8.Text = "Ad Soyad:";
            // 
            // BtnUnuttumEkle
            // 
            this.BtnUnuttumEkle.Location = new System.Drawing.Point(141, 263);
            this.BtnUnuttumEkle.Name = "BtnUnuttumEkle";
            this.BtnUnuttumEkle.Size = new System.Drawing.Size(120, 29);
            this.BtnUnuttumEkle.TabIndex = 34;
            this.BtnUnuttumEkle.Text = "Şifreyi Güncelle";
            this.BtnUnuttumEkle.Click += new System.EventHandler(this.BtnUnuttumEkle_Click);
            // 
            // comboSoruUnuttum
            // 
            this.comboSoruUnuttum.FormattingEnabled = true;
            this.comboSoruUnuttum.Items.AddRange(new object[] {
            "1)En sevdiğiniz renk nedir?",
            "2)İlkokul öğretmeninizin ismi nedir?",
            "3)En sevdiğin rakam hangisidir?"});
            this.comboSoruUnuttum.Location = new System.Drawing.Point(108, 84);
            this.comboSoruUnuttum.Name = "comboSoruUnuttum";
            this.comboSoruUnuttum.Size = new System.Drawing.Size(199, 24);
            this.comboSoruUnuttum.TabIndex = 32;
            // 
            // UnuttumCevap
            // 
            this.UnuttumCevap.Location = new System.Drawing.Point(108, 117);
            this.UnuttumCevap.Name = "UnuttumCevap";
            this.UnuttumCevap.Size = new System.Drawing.Size(199, 22);
            this.UnuttumCevap.TabIndex = 31;
            // 
            // UnuttumSTekrar
            // 
            this.UnuttumSTekrar.Location = new System.Drawing.Point(108, 235);
            this.UnuttumSTekrar.Name = "UnuttumSTekrar";
            this.UnuttumSTekrar.Size = new System.Drawing.Size(199, 22);
            this.UnuttumSTekrar.TabIndex = 29;
            this.UnuttumSTekrar.UseSystemPasswordChar = true;
            // 
            // UnuttumSifre
            // 
            this.UnuttumSifre.Location = new System.Drawing.Point(108, 197);
            this.UnuttumSifre.Name = "UnuttumSifre";
            this.UnuttumSifre.Size = new System.Drawing.Size(199, 22);
            this.UnuttumSifre.TabIndex = 28;
            this.UnuttumSifre.UseSystemPasswordChar = true;
            // 
            // UnuttumKullanici
            // 
            this.UnuttumKullanici.Location = new System.Drawing.Point(108, 46);
            this.UnuttumKullanici.Name = "UnuttumKullanici";
            this.UnuttumKullanici.Size = new System.Drawing.Size(199, 22);
            this.UnuttumKullanici.TabIndex = 27;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 122);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 17);
            this.label6.TabIndex = 25;
            this.label6.Text = "Cevap:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 17);
            this.label5.TabIndex = 24;
            this.label5.Text = "Soru:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 240);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 17);
            this.label3.TabIndex = 22;
            this.label3.Text = "Şifre Tekrar:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 202);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 17);
            this.label2.TabIndex = 21;
            this.label2.Text = "Şifre:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 17);
            this.label1.TabIndex = 20;
            this.label1.Text = "Kullanıcı Adı:";
            // 
            // GiriseDon1
            // 
            this.GiriseDon1.Location = new System.Drawing.Point(6, 308);
            this.GiriseDon1.Name = "GiriseDon1";
            this.GiriseDon1.Size = new System.Drawing.Size(160, 29);
            this.GiriseDon1.TabIndex = 37;
            this.GiriseDon1.Text = "Giriş Sayfasına Geri Dön";
            this.GiriseDon1.Click += new System.EventHandler(this.GiriseDon1_Click);
            // 
            // SifremiUnuttum
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 392);
            this.Controls.Add(this.groupBoxUnuttum);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SifremiUnuttum";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SifremiUnuttum";
            this.groupBoxUnuttum.ResumeLayout(false);
            this.groupBoxUnuttum.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxUnuttum;
        private System.Windows.Forms.TextBox UnuttumAdSoyad;
        private System.Windows.Forms.Label label8;
        private DevExpress.XtraEditors.SimpleButton BtnUnuttumEkle;
        private System.Windows.Forms.ComboBox comboSoruUnuttum;
        private System.Windows.Forms.TextBox UnuttumCevap;
        private System.Windows.Forms.TextBox UnuttumSTekrar;
        private System.Windows.Forms.TextBox UnuttumSifre;
        private System.Windows.Forms.TextBox UnuttumKullanici;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton GiriseDon1;
    }
}