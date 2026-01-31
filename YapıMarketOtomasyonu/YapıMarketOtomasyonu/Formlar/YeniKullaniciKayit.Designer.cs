namespace YapıMarketOtomasyonu.Formlar
{
    partial class YeniKullaniciKayit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YeniKullaniciKayit));
            this.groupBoxYeni = new System.Windows.Forms.GroupBox();
            this.BtnCikis4 = new DevExpress.XtraEditors.SimpleButton();
            this.TxtAdSoyad = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.BtnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.comboSoru = new System.Windows.Forms.ComboBox();
            this.TxtCevap = new System.Windows.Forms.TextBox();
            this.TxtSifreTekrar = new System.Windows.Forms.TextBox();
            this.TxtSifre = new System.Windows.Forms.TextBox();
            this.TxtKullaniciAd = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxYeni.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxYeni
            // 
            this.groupBoxYeni.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBoxYeni.Controls.Add(this.BtnCikis4);
            this.groupBoxYeni.Controls.Add(this.TxtAdSoyad);
            this.groupBoxYeni.Controls.Add(this.label8);
            this.groupBoxYeni.Controls.Add(this.BtnEkle);
            this.groupBoxYeni.Controls.Add(this.comboSoru);
            this.groupBoxYeni.Controls.Add(this.TxtCevap);
            this.groupBoxYeni.Controls.Add(this.TxtSifreTekrar);
            this.groupBoxYeni.Controls.Add(this.TxtSifre);
            this.groupBoxYeni.Controls.Add(this.TxtKullaniciAd);
            this.groupBoxYeni.Controls.Add(this.label6);
            this.groupBoxYeni.Controls.Add(this.label5);
            this.groupBoxYeni.Controls.Add(this.label3);
            this.groupBoxYeni.Controls.Add(this.label2);
            this.groupBoxYeni.Controls.Add(this.label1);
            this.groupBoxYeni.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBoxYeni.Location = new System.Drawing.Point(7, 4);
            this.groupBoxYeni.Name = "groupBoxYeni";
            this.groupBoxYeni.Size = new System.Drawing.Size(359, 336);
            this.groupBoxYeni.TabIndex = 18;
            this.groupBoxYeni.TabStop = false;
            this.groupBoxYeni.Text = "Yeni Kullanıcı ";
            // 
            // BtnCikis4
            // 
            this.BtnCikis4.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.BtnCikis4.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnCikis4.ImageOptions.Image")));
            this.BtnCikis4.Location = new System.Drawing.Point(314, 8);
            this.BtnCikis4.Name = "BtnCikis4";
            this.BtnCikis4.Size = new System.Drawing.Size(45, 42);
            this.BtnCikis4.TabIndex = 19;
            this.BtnCikis4.Click += new System.EventHandler(this.BtnCikis4_Click);
            // 
            // TxtAdSoyad
            // 
            this.TxtAdSoyad.Location = new System.Drawing.Point(112, 67);
            this.TxtAdSoyad.Name = "TxtAdSoyad";
            this.TxtAdSoyad.Size = new System.Drawing.Size(199, 22);
            this.TxtAdSoyad.TabIndex = 36;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(29, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 17);
            this.label8.TabIndex = 35;
            this.label8.Text = "Ad Soyad:";
            // 
            // BtnEkle
            // 
            this.BtnEkle.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnEkle.Appearance.Options.UseFont = true;
            this.BtnEkle.Location = new System.Drawing.Point(151, 285);
            this.BtnEkle.Name = "BtnEkle";
            this.BtnEkle.Size = new System.Drawing.Size(94, 29);
            this.BtnEkle.TabIndex = 34;
            this.BtnEkle.Text = "Ekle";
            this.BtnEkle.Click += new System.EventHandler(this.BtnEkle_Click_1);
            // 
            // comboSoru
            // 
            this.comboSoru.FormattingEnabled = true;
            this.comboSoru.Items.AddRange(new object[] {
            "1)En sevdiğiniz renk nedir?",
            "2)İlkokul öğretmeninizin ismi nedir?",
            "3)En sevdiğin rakam hangisidir?"});
            this.comboSoru.Location = new System.Drawing.Point(112, 213);
            this.comboSoru.Name = "comboSoru";
            this.comboSoru.Size = new System.Drawing.Size(199, 24);
            this.comboSoru.TabIndex = 32;
            // 
            // TxtCevap
            // 
            this.TxtCevap.Location = new System.Drawing.Point(112, 248);
            this.TxtCevap.Name = "TxtCevap";
            this.TxtCevap.Size = new System.Drawing.Size(199, 22);
            this.TxtCevap.TabIndex = 31;
            // 
            // TxtSifreTekrar
            // 
            this.TxtSifreTekrar.Location = new System.Drawing.Point(112, 175);
            this.TxtSifreTekrar.Name = "TxtSifreTekrar";
            this.TxtSifreTekrar.Size = new System.Drawing.Size(199, 22);
            this.TxtSifreTekrar.TabIndex = 29;
            this.TxtSifreTekrar.UseSystemPasswordChar = true;
            // 
            // TxtSifre
            // 
            this.TxtSifre.Location = new System.Drawing.Point(112, 137);
            this.TxtSifre.Name = "TxtSifre";
            this.TxtSifre.Size = new System.Drawing.Size(199, 22);
            this.TxtSifre.TabIndex = 28;
            this.TxtSifre.UseSystemPasswordChar = true;
            // 
            // TxtKullaniciAd
            // 
            this.TxtKullaniciAd.Location = new System.Drawing.Point(112, 101);
            this.TxtKullaniciAd.Name = "TxtKullaniciAd";
            this.TxtKullaniciAd.Size = new System.Drawing.Size(199, 22);
            this.TxtKullaniciAd.TabIndex = 27;
            this.TxtKullaniciAd.TextChanged += new System.EventHandler(this.TxtKullaniciAd_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(54, 251);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 17);
            this.label6.TabIndex = 25;
            this.label6.Text = "Cevap:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(64, 220);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 17);
            this.label5.TabIndex = 24;
            this.label5.Text = "Soru:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(12, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 17);
            this.label3.TabIndex = 22;
            this.label3.Text = "Şifre Tekrar:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(65, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 17);
            this.label2.TabIndex = 21;
            this.label2.Text = "Şifre:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(9, 104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 17);
            this.label1.TabIndex = 20;
            this.label1.Text = "Kullanıcı Adı:";
            // 
            // YeniKullaniciKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(373, 348);
            this.Controls.Add(this.groupBoxYeni);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "YeniKullaniciKayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YeniKullaniciKayit";
            this.groupBoxYeni.ResumeLayout(false);
            this.groupBoxYeni.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBoxYeni;
        private System.Windows.Forms.TextBox TxtAdSoyad;
        private System.Windows.Forms.Label label8;
        private DevExpress.XtraEditors.SimpleButton BtnEkle;
        private System.Windows.Forms.ComboBox comboSoru;
        private System.Windows.Forms.TextBox TxtCevap;
        private System.Windows.Forms.TextBox TxtSifreTekrar;
        private System.Windows.Forms.TextBox TxtSifre;
        private System.Windows.Forms.TextBox TxtKullaniciAd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton BtnCikis4;
    }
}