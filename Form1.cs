using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzTespitServisi? _tespitServisi;
        private YuzTanimaServisi? _tanimaServisi;
        private VideoCapture? _kamera;
        private Mat? _sonHamKare;
        private Rect[] _sonYuzler = Array.Empty<Rect>();

        public Form1()
        {
            InitializeComponent();
            ServisleriBaslat();
        }

        private void ServisleriBaslat()
        {
            try
            {
                _tespitServisi = new YuzTespitServisi("haarcascade_frontalface_default.xml");
                _tanimaServisi = new YuzTanimaServisi();
                _tanimaServisi.ModeliEgit();

                if (_tanimaServisi.ModelEgitildiMi)
                {
                    lblDurum.Text = "Durum: Model hazır (" + _tanimaServisi.SinifSayisi + " sınıf yüklendi).";
                }
                else
                {
                    lblDurum.Text = "Durum: Sistem hazır. Tanıma için en az 2 farklı etiketle örnek ekleyin.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDurum.Text = "Durum: Model dosyası yüklenemedi!";
            }
        }

        private void btnKameraBaslat_Click(object? sender, EventArgs e)
        {
            if (_tespitServisi == null)
            {
                MessageBox.Show("Yüz tespit modeli yüklü değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kamera = new VideoCapture(0);
                if (!_kamera.IsOpened())
                {
                    _kamera.Dispose();
                    _kamera = null;
                    MessageBox.Show("Kamera açılamadı. Bilgisayara bağlı bir kamera olduğundan ve başka uygulama tarafından kullanılmadığından emin olun.", "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                tmrKamera.Start();
                btnKameraBaslat.Enabled = false;
                btnKameraDurdur.Enabled = true;
                lblDurum.Text = "Durum: Kamera aktif, yüz algılama çalışıyor...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kamera başlatılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKameraDurdur_Click(object? sender, EventArgs e)
        {
            KamerayiKapat();
            lblDurum.Text = "Durum: Kamera durduruldu.";
        }

        private void KamerayiKapat()
        {
            tmrKamera.Stop();
            if (_kamera != null)
            {
                _kamera.Release();
                _kamera.Dispose();
                _kamera = null;
            }
            btnKameraBaslat.Enabled = true;
            btnKameraDurdur.Enabled = false;
        }

        private void tmrKamera_Tick(object? sender, EventArgs e)
        {
            if (_kamera == null || !_kamera.IsOpened())
                return;

            using Mat yeniKare = new();
            if (_kamera.Read(yeniKare) && !yeniKare.Empty())
            {
                Cv2.Flip(yeniKare, yeniKare, FlipMode.Y);
                KareyiIsleVeGoster(yeniKare);
            }
        }

        private void btnGoruntuSec_Click(object? sender, EventArgs e)
        {
            if (_tespitServisi == null)
            {
                MessageBox.Show("Yüz tespit modeli yüklü değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using OpenFileDialog dosyaSecici = new();
            dosyaSecici.Title = "Yüz Algılama İçin Görüntü Seçin";
            dosyaSecici.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dosyaSecici.ShowDialog() == DialogResult.OK)
            {
                KamerayiKapat();

                using Mat secilenResim = Cv2.ImRead(dosyaSecici.FileName);
                if (secilenResim.Empty())
                {
                    MessageBox.Show("Seçilen görüntü dosyası okunamadı.", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                KareyiIsleVeGoster(secilenResim);
            }
        }

        private void KareyiIsleVeGoster(Mat gelenKare)
        {
            if (_tespitServisi == null || _tanimaServisi == null)
                return;

            _sonHamKare?.Dispose();
            _sonHamKare = gelenKare.Clone();

            using Mat cizimKaresi = gelenKare.Clone();
            _sonYuzler = _tespitServisi.YuzleriBul(cizimKaresi);

            foreach (Rect yuz in _sonYuzler)
            {
                Cv2.Rectangle(cizimKaresi, yuz, Scalar.LimeGreen, 2);

                var sonuc = _tanimaServisi.YuzuTani(_sonHamKare, yuz);
                string yazi = sonuc.Etiket;

                if (_tanimaServisi.ModelEgitildiMi)
                {
                    yazi = sonuc.Etiket + " (%" + sonuc.GuvenSkoru + ")";
                }

                int yaziY = yuz.Y > 25 ? yuz.Y - 10 : yuz.Y + yuz.Height + 20;
                Cv2.PutText(cizimKaresi, yazi, new OpenCvSharp.Point(yuz.X, yaziY), HersheyFonts.HersheySimplex, 0.65, Scalar.Yellow, 2);
            }

            Bitmap? eskiResim = picGoruntu.Image as Bitmap;
            picGoruntu.Image = BitmapConverter.ToBitmap(cizimKaresi);
            eskiResim?.Dispose();

            lblDurum.Text = "Durum: " + _sonYuzler.Length + " yüz algılandı. Eğitili sınıf sayısı: " + _tanimaServisi.SinifSayisi;
        }

        private void btnOrnekEkle_Click(object? sender, EventArgs e)
        {
            if (_tanimaServisi == null || _sonHamKare == null || _sonYuzler.Length == 0)
            {
                MessageBox.Show("Örnek eklemek için ekranda algılanmış en az bir yüz olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKisiAdi.Text))
            {
                MessageBox.Show("Lütfen kişi etiketi (isim) girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _tanimaServisi.OrnekEkle(_sonHamKare, _sonYuzler[0], txtKisiAdi.Text);
                _tanimaServisi.ModeliEgit();

                MessageBox.Show("'" + txtKisiAdi.Text.Trim() + "' etiketi için yüz örneği kaydedildi ve model güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Örnek eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYuzKaydet_Click(object? sender, EventArgs e)
        {
            if (_sonHamKare == null || _sonYuzler.Length == 0)
            {
                MessageBox.Show("Kaydedilecek algılanmış bir yüz bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kayitKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AlgilananYuzler");
            Directory.CreateDirectory(kayitKlasoru);

            for (int i = 0; i < _sonYuzler.Length; i++)
            {
                using Mat kirpilmis = new(_sonHamKare, _sonYuzler[i]);
                string dosyaYolu = Path.Combine(kayitKlasoru, $"yuz_{DateTime.Now:yyyyMMdd_HHmmss}_{i + 1}.png");
                Cv2.ImWrite(dosyaYolu, kirpilmis);
            }

            MessageBox.Show(_sonYuzler.Length + " adet algılanan yüz 'AlgilananYuzler' klasörüne kaydedildi.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            KamerayiKapat();
            _sonHamKare?.Dispose();
            _tespitServisi?.Dispose();
            _tanimaServisi?.Dispose();
        }
    }
}