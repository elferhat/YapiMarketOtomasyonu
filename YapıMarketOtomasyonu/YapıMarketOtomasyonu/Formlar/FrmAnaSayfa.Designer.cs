namespace YapıMarketOtomasyonu.Formlar
{
    partial class FrmAnaSayfa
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAnaSayfa));
            this.Kullaniciİslemleri = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton7 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton8 = new DevExpress.XtraEditors.SimpleButton();
            this.Müsteriİslemleri = new DevExpress.XtraEditors.SimpleButton();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Kasaİslemleri = new DevExpress.XtraEditors.SimpleButton();
            this.Urunler = new DevExpress.XtraEditors.SimpleButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // Kullaniciİslemleri
            // 
            this.Kullaniciİslemleri.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Kullaniciİslemleri.ImageOptions.Image")));
            this.Kullaniciİslemleri.Location = new System.Drawing.Point(12, 119);
            this.Kullaniciİslemleri.Name = "Kullaniciİslemleri";
            this.Kullaniciİslemleri.Size = new System.Drawing.Size(200, 120);
            this.Kullaniciİslemleri.TabIndex = 2;
            this.Kullaniciİslemleri.Text = "Kullanıcı İşlemleri";
            this.Kullaniciİslemleri.Click += new System.EventHandler(this.Kullaniciİslemleri_Click);
            // 
            // simpleButton7
            // 
            this.simpleButton7.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.simpleButton7.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton7.ImageOptions.Image")));
            this.simpleButton7.Location = new System.Drawing.Point(389, 2);
            this.simpleButton7.Name = "simpleButton7";
            this.simpleButton7.Size = new System.Drawing.Size(40, 36);
            this.simpleButton7.TabIndex = 6;
            this.simpleButton7.Click += new System.EventHandler(this.simpleButton7_Click);
            // 
            // simpleButton8
            // 
            this.simpleButton8.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton8.ImageOptions.Image")));
            this.simpleButton8.Location = new System.Drawing.Point(12, 73);
            this.simpleButton8.Name = "simpleButton8";
            this.simpleButton8.Size = new System.Drawing.Size(174, 40);
            this.simpleButton8.TabIndex = 7;
            this.simpleButton8.Text = "Hesap Makinesi";
            this.simpleButton8.Click += new System.EventHandler(this.simpleButton8_Click);
            // 
            // Müsteriİslemleri
            // 
            this.Müsteriİslemleri.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Müsteriİslemleri.ImageOptions.Image")));
            this.Müsteriİslemleri.Location = new System.Drawing.Point(218, 119);
            this.Müsteriİslemleri.Name = "Müsteriİslemleri";
            this.Müsteriİslemleri.Size = new System.Drawing.Size(211, 120);
            this.Müsteriİslemleri.TabIndex = 9;
            this.Müsteriİslemleri.Text = "Personel İşlemleri";
            this.Müsteriİslemleri.Click += new System.EventHandler(this.Müsteriİslemleri_Click);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Location = new System.Drawing.Point(-1, -2);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(137, 51);
            this.textBox1.TabIndex = 12;
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(7, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 25);
            this.label1.TabIndex = 13;
            this.label1.Text = "ANA SAYFA";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Kasaİslemleri
            // 
            this.Kasaİslemleri.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Kasaİslemleri.ImageOptions.Image")));
            this.Kasaİslemleri.Location = new System.Drawing.Point(218, 245);
            this.Kasaİslemleri.Name = "Kasaİslemleri";
            this.Kasaİslemleri.Size = new System.Drawing.Size(211, 120);
            this.Kasaİslemleri.TabIndex = 14;
            this.Kasaİslemleri.Text = "Satış İşlemleri";
            this.Kasaİslemleri.Click += new System.EventHandler(this.Kasaİslemleri_Click);
            // 
            // Urunler
            // 
            this.Urunler.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Urunler.ImageOptions.Image")));
            this.Urunler.Location = new System.Drawing.Point(12, 245);
            this.Urunler.Name = "Urunler";
            this.Urunler.Size = new System.Drawing.Size(200, 120);
            this.Urunler.TabIndex = 15;
            this.Urunler.Text = "Ürünler";
            this.Urunler.Click += new System.EventHandler(this.Urunler_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(176, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 17);
            this.label2.TabIndex = 16;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(232, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 18);
            this.label3.TabIndex = 17;
            this.label3.Text = "label3";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(287, 73);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(142, 40);
            this.simpleButton1.TabIndex = 18;
            this.simpleButton1.Text = "Hakkımızda";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // FrmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(437, 382);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Urunler);
            this.Controls.Add(this.Kasaİslemleri);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.Müsteriİslemleri);
            this.Controls.Add(this.simpleButton8);
            this.Controls.Add(this.simpleButton7);
            this.Controls.Add(this.Kullaniciİslemleri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAnaSayfa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.FrmAnaSayfa_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton Kullaniciİslemleri;
        private DevExpress.XtraEditors.SimpleButton simpleButton7;
        private DevExpress.XtraEditors.SimpleButton simpleButton8;
        private DevExpress.XtraEditors.SimpleButton Müsteriİslemleri;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton Kasaİslemleri;
        private DevExpress.XtraEditors.SimpleButton Urunler;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Timer timer1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}