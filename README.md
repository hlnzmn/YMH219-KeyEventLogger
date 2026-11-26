# YMH219-KeyEventLogger (Eğitsel Key Event Logger)

**Öğrenci Adı Soyadı:** Helin Özmen  
**Öğrenci Numarası:** 260541120

## Proje Amacı
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen bu masaüstü uygulamasında; klavye olaylarının (`KeyDown`) yakalanması, zaman damgası ile kayıt altına alınması ve metin dosyasına (`.txt`) aktarılması nesne tabanlı programlama prensipleriyle uygulanmıştır. Uygulama güvenlik ve etik kurallar gereği yalnızca kendi penceresi odaktayken (aktifken) çalışmaktadır.

## Kullanılan Teknolojiler
* C# / .NET Windows Forms
* System.IO (`StreamWriter` ve `SaveFileDialog` ile dosya kaydetme)
* Nesne Tabanlı Programlama (`TusKaydi` sınıfı ile her tuş basımının nesne olarak modellenmesi)

## Kurulum ve Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. `YMH219-KeyEventLogger.slnx` (veya `.sln`) dosyasını Visual Studio ile açın.
3. `F5` tuşuna basarak veya `Başlat` butonuna tıklayarak uygulamayı çalıştırın.

## Temel Özellikler
* **Kaydı Başlat / Durdur:** Kullanıcının açık onayı ile tuş dinlemeyi başlatma ve durdurma.
* **Anlık Durum ve Sayaç Göstergesi:** Kaydın aktif veya pasif olduğunu renkli etiket ile gösterme ve yakalanan toplam tuş sayısını sayma.
* **Zaman Damgalı Listeleme:** Yalnızca uygulama penceresi aktifken basılan tuşları tarih-saat bilgisiyle birlikte `ListBox` üzerinde görüntüleme.
* **Listeyi Temizleme:** Ekrandaki ve bellekteki tüm kayıtları tek tıkla sıfırlama.
* **.TXT Olarak Kaydetme:** Yakalanan tuş kayıtlarını kullanıcının seçtiği konuma metin dosyası olarak dışa aktarma.

## Ekran Görüntüleri
<img width="1020" height="618" alt="image" src="https://github.com/user-attachments/assets/83edea19-45a3-4803-8023-eba38462c5d3" />
<img width="1030" height="628" alt="image" src="https://github.com/user-attachments/assets/b1c526c4-4100-4ccb-b83e-2cfb20411b19" />


## Bilinen Sınırlamalar / Geliştirme Notları
* Uygulama yalnızca kendi formu aktifken (`KeyPreview = true`) tuş olaylarını yakalamaktadır; arka planda veya sistem genelinde (global hook) izleme yapmamaktadır.
