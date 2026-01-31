namespace YapıMarketOtomasyonu.Formlar
{
    partial class Sil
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sil));
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.Temizlee = new DevExpress.XtraEditors.SimpleButton();
            this.TxtKullaniciAdi3 = new DevExpress.XtraEditors.TextEdit();
            this.SilButtton = new DevExpress.XtraEditors.SimpleButton();
            this.LblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            this.TxtSifre3 = new DevExpress.XtraEditors.TextEdit();
            this.LblSifre = new DevExpress.XtraEditors.LabelControl();
            this.BtnCikis5 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciAdi3.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifre3.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.BtnCikis5);
            this.groupControl2.Controls.Add(this.Temizlee);
            this.groupControl2.Controls.Add(this.TxtKullaniciAdi3);
            this.groupControl2.Controls.Add(this.SilButtton);
            this.groupControl2.Controls.Add(this.LblKullaniciAdi);
            this.groupControl2.Controls.Add(this.TxtSifre3);
            this.groupControl2.Controls.Add(this.LblSifre);
            this.groupControl2.Location = new System.Drawing.Point(12, 12);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(527, 316);
            this.groupControl2.TabIndex = 18;
            this.groupControl2.Text = "Kullanıcı Sil";
            // 
            // Temizlee
            // 
            this.Temizlee.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Temizlee.Appearance.Options.UseFont = true;
            this.Temizlee.Location = new System.Drawing.Point(314, 175);
            this.Temizlee.Name = "Temizlee";
            this.Temizlee.Size = new System.Drawing.Size(126, 29);
            this.Temizlee.TabIndex = 16;
            this.Temizlee.Text = "Temizle";
            this.Temizlee.Click += new System.EventHandler(this.Temizlee_Click);
            // 
            // TxtKullaniciAdi3
            // 
            this.TxtKullaniciAdi3.Location = new System.Drawing.Point(180, 82);
            this.TxtKullaniciAdi3.Name = "TxtKullaniciAdi3";
            this.TxtKullaniciAdi3.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtKullaniciAdi3.Properties.Appearance.Options.UseFont = true;
            this.TxtKullaniciAdi3.Size = new System.Drawing.Size(260, 24);
            this.TxtKullaniciAdi3.TabIndex = 10;
            // 
            // SilButtton
            // 
            this.SilButtton.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SilButtton.Appearance.Options.UseFont = true;
            this.SilButtton.Location = new System.Drawing.Point(180, 175);
            this.SilButtton.Name = "SilButtton";
            this.SilButtton.Size = new System.Drawing.Size(126, 29);
            this.SilButtton.TabIndex = 15;
            this.SilButtton.Text = "Kullanıcıyı Sil";
            this.SilButtton.Click += new System.EventHandler(this.SilButtton_Click);
            // 
            // LblKullaniciAdi
            // 
            this.LblKullaniciAdi.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblKullaniciAdi.Appearance.Options.UseFont = true;
            this.LblKullaniciAdi.Location = new System.Drawing.Point(62, 83);
            this.LblKullaniciAdi.Name = "LblKullaniciAdi";
            this.LblKullaniciAdi.Size = new System.Drawing.Size(112, 21);
            this.LblKullaniciAdi.TabIndex = 8;
            this.LblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // TxtSifre3
            // 
            this.TxtSifre3.Location = new System.Drawing.Point(180, 125);
            this.TxtSifre3.Name = "TxtSifre3";
            this.TxtSifre3.Size = new System.Drawing.Size(259, 22);
            this.TxtSifre3.TabIndex = 14;
            // 
            // LblSifre
            // 
            this.LblSifre.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblSifre.Appearance.Options.UseFont = true;
            this.LblSifre.Location = new System.Drawing.Point(62, 124);
            this.LblSifre.Name = "LblSifre";
            this.LblSifre.Size = new System.Drawing.Size(113, 21);
            this.LblSifre.TabIndex = 9;
            this.LblSifre.Text = "Mevcut Şifre:";
            // 
            // BtnCikis5
            // 
            this.BtnCikis5.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.BtnCikis5.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnCikis4.ImageOptions.Image")));
            this.BtnCikis5.Location = new System.Drawing.Point(482, 28);
            this.BtnCikis5.Name = "BtnCikis5";
            this.BtnCikis5.Size = new System.Drawing.Size(45, 42);
            this.BtnCikis5.TabIndex = 20;
            this.BtnCikis5.Click += new System.EventHandler(this.BtnCikis5_Click);
            // 
            // Sil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(551, 332);
            this.Controls.Add(this.groupControl2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Sil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sil";
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciAdi3.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifre3.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraEditors.SimpleButton Temizlee;
        private DevExpress.XtraEditors.TextEdit TxtKullaniciAdi3;
        private DevExpress.XtraEditors.SimpleButton SilButtton;
        private DevExpress.XtraEditors.LabelControl LblKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit TxtSifre3;
        private DevExpress.XtraEditors.LabelControl LblSifre;
        private DevExpress.XtraEditors.SimpleButton BtnCikis5;
    }
}