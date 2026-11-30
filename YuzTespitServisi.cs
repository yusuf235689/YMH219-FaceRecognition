using System;
using System.IO;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    public class YuzTespitServisi : IDisposable
    {
        private readonly CascadeClassifier _yuzSiniflandirici;

        public YuzTespitServisi(string modelDosyaAdi = "haarcascade_frontalface_default.xml")
        {
            string tamYol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, modelDosyaAdi);

            if (!File.Exists(tamYol))
            {
                throw new FileNotFoundException(
                    $"Yüz algılama model dosyası bulunamadı: {modelDosyaAdi}\n" +
                    "Dosyanın proje klasöründe olduğundan ve 'Copy if newer' ayarının seçildiğinden emin olun.");
            }

            _yuzSiniflandirici = new CascadeClassifier(tamYol);
        }

        // Görüntü üzerindeki tüm yüz bölgelerini dikdörtgen koordinatları olarak döndürür
        public Rect[] YuzleriBul(Mat kare)
        {
            if (kare == null || kare.Empty())
                return Array.Empty<Rect>();

            using Mat griKare = new();
            Cv2.CvtColor(kare, griKare, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(griKare, griKare);

            return _yuzSiniflandirici.DetectMultiScale(
                image: griKare,
                scaleFactor: 1.15,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new OpenCvSharp.Size(60, 60));
        }

        public void Dispose()
        {
            _yuzSiniflandirici.Dispose();
        }
    }
}