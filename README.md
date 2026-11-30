# YMH219 - OpenCV ile Yüz Algılama ve Tanıma (YMH219-FaceRecognition)

- Ad: Yusuf
- Soyad: DEMİRELLİ
- Öğrenci No: 235542013
- Ders: YMH219 - Nesne Tabanlı Programlama

## Projenin Amacı
Bu proje, C# ve OpenCV tabanlı **OpenCvSharp4** kütüphanesini kullanarak canlı web kamerası veya bilgisayardan seçilen görüntü dosyaları üzerinden yüz tespiti (Face Detection) ve yerel örnek kümesiyle yüz tanıma/etiketleme (Face Recognition) işlemlerini gerçekleştiren bir Windows Forms masaüstü uygulamasıdır.

## Kullanılan Teknolojiler ve Mimari Yapı
- **Programlama Dili & Çatı:** C# / .NET Windows Forms
- **Görüntü İşleme Kütüphanesi:** `OpenCvSharp4`, `OpenCvSharp4.runtime.win`, `OpenCvSharp4.Extensions`
- **Yüz Algılama Modeli:** Haar Cascade (`haarcascade_frontalface_default.xml`)
- **Yüz Tanıma Algoritması:** OpenCV `LBPHFaceRecognizer` (Local Binary Patterns Histograms)

### Sınıf Tasarımı
1. **`YuzTespitServisi.cs`**: Görüntüyü gri tonlamaya dönüştürür, histogram eşitleme uygular ve karedeki bir veya birden fazla yüz bölgesinin koordinatlarını (`Rect[]`) döndürür.
2. **`YuzTanimaServisi.cs`**: Yerel `VeriSeti/` klasöründeki en az iki farklı etikete ait yüz örneklerini kullanarak LBPH modelini eğitir ve tespit edilen yüzler için tahmin edilen etiketi ve güven skorunu (%) hesaplar.
3. **`Form1.cs`**: Kamera başlatma/durdurma, dosyadan görüntü seçme, yeni yüz örneği ekleyip modeli yeniden eğitme, algılanan yüzleri `AlgilananYuzler/` klasörüne kaydetme ve hata yönetimi süreçlerini yönetir.

## Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   
   git clone [https://github.com/yusuf235689/YMH219-FaceRecognition.git](https://github.com/yusuf235689/YMH219-FaceRecognition.git)
   Sonrasında yukarıda yer alan start tuşuna veya F5 tuşuna basın. Program arayüzünde eğitme, kaydetme, kamerayı başlat, durdur seçenekleri bulunmaktadır.

   # Ekran Görüntüleri
<img width="892" height="570" alt="Ekran görüntüsü 2026-11-30 190557" src="https://github.com/user-attachments/assets/1264e94a-4bef-4401-ab8a-6f105e8afdcd" />
<img width="893" height="564" alt="Ekran görüntüsü 2026-11-30 190615" src="https://github.com/user-attachments/assets/948f33b0-d147-4211-8cc2-6f4484a4d6d5" />

    
