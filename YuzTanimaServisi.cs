using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    public class YuzTanimaServisi : IDisposable
    {
        private readonly LBPHFaceRecognizer _tanimaModeli;
        private readonly Dictionary<int, string> _etiketSozlugu = new();
        private readonly string _veriSetiKlasoru;

        public bool ModelEgitildiMi { get; private set; }
        public int SinifSayisi => _etiketSozlugu.Count;

        public YuzTanimaServisi()
        {
            _tanimaModeli = LBPHFaceRecognizer.Create(radius: 1, neighbors: 8, gridX: 8, gridY: 8);
            _veriSetiKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VeriSeti");
            Directory.CreateDirectory(_veriSetiKlasoru);
        }

        // Yeni bir yüz örneğini ilgili etiket klasörüne gri tonlamalı ve 150x150 boyutunda kaydeder
        public void OrnekEkle(Mat kare, Rect yuzAlani, string kisiEtiketi)
        {
            if (string.IsNullOrWhiteSpace(kisiEtiketi))
                throw new ArgumentException("Kişi etiketi boş bırakılamaz.");

            string temizEtiket = string.Join("_", kisiEtiketi.Trim().Split(Path.GetInvalidFileNameChars()));
            string kisiKlasoru = Path.Combine(_veriSetiKlasoru, temizEtiket);
            Directory.CreateDirectory(kisiKlasoru);

            using Mat kirpilmisYuz = new(kare, yuzAlani);
            using Mat griYuz = new();
            using Mat boyutluYuz = new();

            Cv2.CvtColor(kirpilmisYuz, griYuz, ColorConversionCodes.BGR2GRAY);
            Cv2.Resize(griYuz, boyutluYuz, new OpenCvSharp.Size(150, 150));

            string dosyaAdi = $"ornek_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            Cv2.ImWrite(Path.Combine(kisiKlasoru, dosyaAdi), boyutluYuz);
        }

        // VeriSeti klasöründeki tüm etiket klasörlerini okuyup LBPH modelini eğitir
        public void ModeliEgit()
        {
            _etiketSozlugu.Clear();
            ModelEgitildiMi = false;

            if (!Directory.Exists(_veriSetiKlasoru))
                return;

            var kisiKlasorleri = Directory.GetDirectories(_veriSetiKlasoru)
                .OrderBy(k => k)
                .ToList();

            List<Mat> egitimGoruntuleri = new();
            List<int> etiketIdleri = new();

            int mevcutId = 0;
            foreach (string klasor in kisiKlasorleri)
            {
                var dosyalar = Directory.GetFiles(klasor, "*.png")
                    .Concat(Directory.GetFiles(klasor, "*.jpg"))
                    .ToList();

                if (dosyalar.Count == 0)
                    continue;

                string etiketAdi = Path.GetFileName(klasor);
                _etiketSozlugu[mevcutId] = etiketAdi;

                foreach (string dosya in dosyalar)
                {
                    Mat goruntu = Cv2.ImRead(dosya, ImreadModes.Grayscale);
                    if (goruntu.Empty()) continue;

                    Cv2.Resize(goruntu, goruntu, new OpenCvSharp.Size(150, 150));
                    egitimGoruntuleri.Add(goruntu);
                    etiketIdleri.Add(mevcutId);
                }

                mevcutId++;
            }

            if (egitimGoruntuleri.Count > 0)
            {
                _tanimaModeli.Train(egitimGoruntuleri, etiketIdleri);
                ModelEgitildiMi = true;
            }

            foreach (var img in egitimGoruntuleri)
                img.Dispose();
        }

        // Tespit edilen tek bir yüz bölgesini analiz edip Etiket ve Güven Skoru (%) döndürür
        public (string Etiket, double GuvenSkoru) YuzuTani(Mat kare, Rect yuzAlani)
        {
            if (!ModelEgitildiMi || _etiketSozlugu.Count == 0)
                return ("Eğitimsiz (Örnek Ekleyin)", 0);

            using Mat kirpilmisYuz = new(kare, yuzAlani);
            using Mat griYuz = new();
            using Mat boyutluYuz = new();

            Cv2.CvtColor(kirpilmisYuz, griYuz, ColorConversionCodes.BGR2GRAY);
            Cv2.Resize(griYuz, boyutluYuz, new OpenCvSharp.Size(150, 150));

            _tanimaModeli.Predict(boyutluYuz, out int tahminId, out double mesafe);

            // LBPH mesafe değeri düştükçe benzerlik artar (0 = tam eşleşme, >95 = bilinmeyen)
            double guvenYuzdesi = Math.Clamp(100.0 - (mesafe * 0.8), 0, 100);

            if (mesafe > 95 || !_etiketSozlugu.TryGetValue(tahminId, out string? etiket))
                return ("Bilinmeyen Kişi", Math.Round(guvenYuzdesi, 1));

            return (etiket, Math.Round(guvenYuzdesi, 1));
        }

        public void Dispose()
        {
            _tanimaModeli.Dispose();
        }
    }
}