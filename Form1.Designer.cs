namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox picGoruntu;
        private System.Windows.Forms.Button btnKameraBaslat;
        private System.Windows.Forms.Button btnKameraDurdur;
        private System.Windows.Forms.Button btnGoruntuSec;
        private System.Windows.Forms.Button btnYuzKaydet;
        private System.Windows.Forms.TextBox txtKisiAdi;
        private System.Windows.Forms.Button btnOrnekEkle;
        private System.Windows.Forms.Label lblKisiAdi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Timer tmrKamera;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picGoruntu = new System.Windows.Forms.PictureBox();
            this.btnKameraBaslat = new System.Windows.Forms.Button();
            this.btnKameraDurdur = new System.Windows.Forms.Button();
            this.btnGoruntuSec = new System.Windows.Forms.Button();
            this.btnYuzKaydet = new System.Windows.Forms.Button();
            this.lblKisiAdi = new System.Windows.Forms.Label();
            this.txtKisiAdi = new System.Windows.Forms.TextBox();
            this.btnOrnekEkle = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.tmrKamera = new System.Windows.Forms.Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).BeginInit();
            this.SuspendLayout();

            // picGoruntu
            this.picGoruntu.BackColor = System.Drawing.Color.Black;
            this.picGoruntu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picGoruntu.Location = new System.Drawing.Point(15, 15);
            this.picGoruntu.Name = "picGoruntu";
            this.picGoruntu.Size = new System.Drawing.Size(640, 480);
            this.picGoruntu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGoruntu.TabIndex = 0;
            this.picGoruntu.TabStop = false;

            // btnKameraBaslat
            this.btnKameraBaslat.Location = new System.Drawing.Point(675, 15);
            this.btnKameraBaslat.Name = "btnKameraBaslat";
            this.btnKameraBaslat.Size = new System.Drawing.Size(200, 38);
            this.btnKameraBaslat.Text = "Kamerayı Başlat";
            this.btnKameraBaslat.UseVisualStyleBackColor = true;
            this.btnKameraBaslat.Click += new System.EventHandler(this.btnKameraBaslat_Click);

            // btnKameraDurdur
            this.btnKameraDurdur.Enabled = false;
            this.btnKameraDurdur.Location = new System.Drawing.Point(675, 62);
            this.btnKameraDurdur.Name = "btnKameraDurdur";
            this.btnKameraDurdur.Size = new System.Drawing.Size(200, 38);
            this.btnKameraDurdur.Text = "Kamerayı Durdur";
            this.btnKameraDurdur.UseVisualStyleBackColor = true;
            this.btnKameraDurdur.Click += new System.EventHandler(this.btnKameraDurdur_Click);

            // btnGoruntuSec
            this.btnGoruntuSec.Location = new System.Drawing.Point(675, 118);
            this.btnGoruntuSec.Name = "btnGoruntuSec";
            this.btnGoruntuSec.Size = new System.Drawing.Size(200, 38);
            this.btnGoruntuSec.Text = "Dosyadan Görüntü Seç";
            this.btnGoruntuSec.UseVisualStyleBackColor = true;
            this.btnGoruntuSec.Click += new System.EventHandler(this.btnGoruntuSec_Click);

            // btnYuzKaydet
            this.btnYuzKaydet.Location = new System.Drawing.Point(675, 165);
            this.btnYuzKaydet.Name = "btnYuzKaydet";
            this.btnYuzKaydet.Size = new System.Drawing.Size(200, 38);
            this.btnYuzKaydet.Text = "Algılanan Yüzü Kaydet";
            this.btnYuzKaydet.UseVisualStyleBackColor = true;
            this.btnYuzKaydet.Click += new System.EventHandler(this.btnYuzKaydet_Click);

            // lblKisiAdi
            this.lblKisiAdi.AutoSize = true;
            this.lblKisiAdi.Location = new System.Drawing.Point(675, 235);
            this.lblKisiAdi.Name = "lblKisiAdi";
            this.lblKisiAdi.Size = new System.Drawing.Size(130, 15);
            this.lblKisiAdi.Text = "Eğitim İçin Kişi Etiketi:";

            // txtKisiAdi
            this.txtKisiAdi.Location = new System.Drawing.Point(675, 258);
            this.txtKisiAdi.Name = "txtKisiAdi";
            this.txtKisiAdi.Size = new System.Drawing.Size(200, 23);

            // btnOrnekEkle
            this.btnOrnekEkle.Location = new System.Drawing.Point(675, 290);
            this.btnOrnekEkle.Name = "btnOrnekEkle";
            this.btnOrnekEkle.Size = new System.Drawing.Size(200, 42);
            this.btnOrnekEkle.Text = "Yüz Örneği Ekle ve Eğit";
            this.btnOrnekEkle.UseVisualStyleBackColor = true;
            this.btnOrnekEkle.Click += new System.EventHandler(this.btnOrnekEkle_Click);

            // lblDurum
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(15, 508);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(120, 15);
            this.lblDurum.Text = "Durum: Hazır";

            // tmrKamera
            this.tmrKamera.Interval = 40;
            this.tmrKamera.Tick += new System.EventHandler(this.tmrKamera_Tick);

            // Form1
            this.ClientSize = new System.Drawing.Size(895, 540);
            this.Controls.Add(this.picGoruntu);
            this.Controls.Add(this.btnKameraBaslat);
            this.Controls.Add(this.btnKameraDurdur);
            this.Controls.Add(this.btnGoruntuSec);
            this.Controls.Add(this.btnYuzKaydet);
            this.Controls.Add(this.lblKisiAdi);
            this.Controls.Add(this.txtKisiAdi);
            this.Controls.Add(this.btnOrnekEkle);
            this.Controls.Add(this.lblDurum);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - OpenCV Yüz Algılama ve Tanıma";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}