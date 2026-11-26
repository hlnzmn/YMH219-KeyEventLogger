namespace YMH219_KeyEventLogger
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDurum = new Label();
            lblSayac = new Label();
            lstKayitlar = new ListBox();
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.ForeColor = Color.Red;
            lblDurum.Location = new Point(58, 68);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(213, 25);
            lblDurum.TabIndex = 0;
            lblDurum.Text = "Durum : Kayıt durduruldu";
            // 
            // lblSayac
            // 
            lblSayac.AutoSize = true;
            lblSayac.Location = new Point(58, 121);
            lblSayac.Name = "lblSayac";
            lblSayac.Size = new Size(189, 25);
            lblSayac.TabIndex = 1;
            lblSayac.Text = "Yakalanan Tuş Sayısı: 0";
            // 
            // lstKayitlar
            // 
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.Location = new Point(302, 99);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(406, 129);
            lstKayitlar.TabIndex = 2;
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(12, 404);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(152, 34);
            btnBaslat.TabIndex = 3;
            btnBaslat.TabStop = false;
            btnBaslat.Text = "Kaydı başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.Enabled = false;
            btnDurdur.Location = new Point(176, 404);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(130, 34);
            btnDurdur.TabIndex = 4;
            btnDurdur.TabStop = false;
            btnDurdur.Text = "Kaydı durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(312, 404);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(157, 34);
            btnTemizle.TabIndex = 5;
            btnTemizle.TabStop = false;
            btnTemizle.Text = "Listeyi temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(503, 404);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(174, 34);
            btnKaydet.TabIndex = 6;
            btnKaydet.TabStop = false;
            btnKaydet.Text = ".TXT olarak kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(lstKayitlar);
            Controls.Add(lblSayac);
            Controls.Add(lblDurum);
            KeyPreview = true;
            Name = "Form1";
            Text = "YMH219 - Eğitsel Key Event Logger";
            KeyDown += Form1_KeyDown;
            PreviewKeyDown += True;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDurum;
        private Label lblSayac;
        private ListBox lstKayitlar;
        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
    }
}
