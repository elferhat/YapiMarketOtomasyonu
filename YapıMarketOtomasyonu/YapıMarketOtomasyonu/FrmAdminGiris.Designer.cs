namespace YapıMarketOtomasyonu
{
    partial class FrmAdminGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAdminGiris));
            this.AdminResim = new DevExpress.XtraEditors.PictureEdit();
            this.LblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            this.LblSifre = new DevExpress.XtraEditors.LabelControl();
            this.TxtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            this.BtnGirisYap = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.BeniHatirla = new System.Windows.Forms.CheckBox();
            this.Cikis = new DevExpress.XtraEditors.SimpleButton();
            this.TxtSifre = new DevExpress.XtraEditors.TextEdit();
            this.BtnGizle = new System.Windows.Forms.Button();
            this.BtnGoster = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.AdminResim.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifre.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // AdminResim
            // 
            this.AdminResim.EditValue = ((object)(resources.GetObject("AdminResim.EditValue")));
            this.AdminResim.Location = new System.Drawing.Point(2, 1);
            this.AdminResim.Name = "AdminResim";
            this.AdminResim.Properties.PictureAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.AdminResim.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.AdminResim.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.AdminResim.Size = new System.Drawing.Size(660, 554);
            this.AdminResim.TabIndex = 0;
            // 
            // LblKullaniciAdi
            // 
            this.LblKullaniciAdi.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblKullaniciAdi.Appearance.Options.UseFont = true;
            this.LblKullaniciAdi.Location = new System.Drawing.Point(183, 404);
            this.LblKullaniciAdi.Name = "LblKullaniciAdi";
            this.LblKullaniciAdi.Size = new System.Drawing.Size(112, 21);
            this.LblKullaniciAdi.TabIndex = 1;
            this.LblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // LblSifre
            // 
            this.LblSifre.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblSifre.Appearance.Options.UseFont = true;
            this.LblSifre.Location = new System.Drawing.Point(249, 443);
            this.LblSifre.Name = "LblSifre";
            this.LblSifre.Size = new System.Drawing.Size(46, 21);
            this.LblSifre.TabIndex = 2;
            this.LblSifre.Text = "Şifre:";
            // 
            // TxtKullaniciAdi
            // 
            this.TxtKullaniciAdi.Location = new System.Drawing.Point(301, 401);
            this.TxtKullaniciAdi.Name = "TxtKullaniciAdi";
            this.TxtKullaniciAdi.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtKullaniciAdi.Properties.Appearance.Options.UseFont = true;
            this.TxtKullaniciAdi.Properties.AutoHeight = false;
            this.TxtKullaniciAdi.Size = new System.Drawing.Size(250, 30);
            this.TxtKullaniciAdi.TabIndex = 3;
            this.TxtKullaniciAdi.EditValueChanged += new System.EventHandler(this.TxtKullaniciAdi_EditValueChanged);
            this.TxtKullaniciAdi.Click += new System.EventHandler(this.TxtKullaniciAdi_Click);
            this.TxtKullaniciAdi.Validating += new System.ComponentModel.CancelEventHandler(this.TxtKullaniciAdi_Validating);
            // 
            // BtnGirisYap
            // 
            this.BtnGirisYap.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnGirisYap.Appearance.Options.UseFont = true;
            this.BtnGirisYap.Location = new System.Drawing.Point(301, 516);
            this.BtnGirisYap.Name = "BtnGirisYap";
            this.BtnGirisYap.Size = new System.Drawing.Size(103, 29);
            this.BtnGirisYap.TabIndex = 5;
            this.BtnGirisYap.Text = "Giriş Yap";
            this.BtnGirisYap.Click += new System.EventHandler(this.BtnGirisYap_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(434, 480);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "Şifemi Unuttum";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // BeniHatirla
            // 
            this.BeniHatirla.AutoSize = true;
            this.BeniHatirla.Location = new System.Drawing.Point(301, 476);
            this.BeniHatirla.Name = "BeniHatirla";
            this.BeniHatirla.Size = new System.Drawing.Size(103, 21);
            this.BeniHatirla.TabIndex = 8;
            this.BeniHatirla.Text = "Beni Hatırla";
            this.BeniHatirla.UseVisualStyleBackColor = true;
            this.BeniHatirla.CheckedChanged += new System.EventHandler(this.BeniHatirla_CheckedChanged);
            // 
            // Cikis
            // 
            this.Cikis.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Cikis.Appearance.Options.UseFont = true;
            this.Cikis.Location = new System.Drawing.Point(448, 516);
            this.Cikis.Name = "Cikis";
            this.Cikis.Size = new System.Drawing.Size(103, 29);
            this.Cikis.TabIndex = 9;
            this.Cikis.Text = "Çıkış";
            this.Cikis.Click += new System.EventHandler(this.Cikis_Click);
            // 
            // TxtSifre
            // 
            this.TxtSifre.AllowDrop = true;
            this.TxtSifre.EnterMoveNextControl = true;
            this.TxtSifre.Location = new System.Drawing.Point(301, 440);
            this.TxtSifre.Name = "TxtSifre";
            this.TxtSifre.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtSifre.Properties.Appearance.Options.UseFont = true;
            this.TxtSifre.Properties.AutoHeight = false;
            this.TxtSifre.Properties.UseSystemPasswordChar = true;
            this.TxtSifre.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtSifre.Size = new System.Drawing.Size(250, 30);
            this.TxtSifre.TabIndex = 10;
            this.TxtSifre.EditValueChanged += new System.EventHandler(this.TxtSifre_EditValueChanged);
            // 
            // BtnGizle
            // 
            this.BtnGizle.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnGizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGizle.Image = ((System.Drawing.Image)(resources.GetObject("BtnGizle.Image")));
            this.BtnGizle.Location = new System.Drawing.Point(511, 441);
            this.BtnGizle.Name = "BtnGizle";
            this.BtnGizle.Size = new System.Drawing.Size(40, 28);
            this.BtnGizle.TabIndex = 11;
            this.BtnGizle.UseVisualStyleBackColor = false;
            this.BtnGizle.Click += new System.EventHandler(this.BtnGizle_Click);
            // 
            // BtnGoster
            // 
            this.BtnGoster.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnGoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGoster.Image = ((System.Drawing.Image)(resources.GetObject("BtnGoster.Image")));
            this.BtnGoster.Location = new System.Drawing.Point(511, 442);
            this.BtnGoster.Name = "BtnGoster";
            this.BtnGoster.Size = new System.Drawing.Size(40, 28);
            this.BtnGoster.TabIndex = 12;
            this.BtnGoster.UseVisualStyleBackColor = false;
            this.BtnGoster.Click += new System.EventHandler(this.BtnGoster_Click_1);
            // 
            // FrmAdminGiris
            // 
            this.AcceptButton = this.BtnGirisYap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(660, 557);
            this.Controls.Add(this.BtnGoster);
            this.Controls.Add(this.BtnGizle);
            this.Controls.Add(this.TxtSifre);
            this.Controls.Add(this.Cikis);
            this.Controls.Add(this.BeniHatirla);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnGirisYap);
            this.Controls.Add(this.TxtKullaniciAdi);
            this.Controls.Add(this.LblSifre);
            this.Controls.Add(this.LblKullaniciAdi);
            this.Controls.Add(this.AdminResim);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAdminGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Giris";
            this.MinimumSizeChanged += new System.EventHandler(this.FrmAdminGiris_MinimumSizeChanged);
            this.Load += new System.EventHandler(this.FrmAdminGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AdminResim.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifre.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.PictureEdit AdminResim;
        private DevExpress.XtraEditors.LabelControl LblKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl LblSifre;
        private DevExpress.XtraEditors.TextEdit TxtKullaniciAdi;
        private DevExpress.XtraEditors.SimpleButton BtnGirisYap;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox BeniHatirla;
        private DevExpress.XtraEditors.SimpleButton Cikis;
        public DevExpress.XtraEditors.TextEdit TxtSifre;
        private System.Windows.Forms.Button BtnGizle;
        private System.Windows.Forms.Button BtnGoster;
    }
}

