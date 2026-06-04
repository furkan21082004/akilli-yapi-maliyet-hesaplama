# Akıllı Yapı Hesaplama

Akıllı Yapı Hesaplama, kullanıcıların yapı türü, proje özellikleri, kalite seviyesi ve malzeme tercihlerini belirleyerek yaklaşık yapı maliyetlerini hesaplayabilmelerini sağlayan .NET MAUI tabanlı mobil uygulamadır.

Uygulama; maliyet hesaplama, kalite paketleri karşılaştırma, malzeme analizi, grafiksel raporlama ve rapor kaydetme özelliklerini tek bir platformda sunmaktadır.

## Kullanılan Teknolojiler

* .NET MAUI
* C#
* XAML
* SQLite
* LiveCharts2
* MVVM Mimarisi

---

# Uygulama Ekranları

## Splash Screen

Uygulama açıldığında kullanıcıyı karşılayan başlangıç ekranıdır. Uygulama kimliği ve genel tasarım dili bu ekranda sunulmaktadır.

![Splash](screenshots/01_splash.png)

---

## Ana Sayfa

Uygulamanın merkez ekranıdır. Kullanıcı yeni maliyet hesabı başlatabilir, kayıtlı raporlarını görüntüleyebilir veya ayarlar bölümüne erişebilir.

![Ana Sayfa](screenshots/02_home.png)

---

## Yeni Hesaplama

Maliyet hesaplama sürecinin başlangıç ekranıdır. Kullanıcı adım adım ilerleyerek proje bilgilerini sisteme girmektedir.

![Yeni Hesaplama](screenshots/03_yeni_hesaplama.png)

---

## Yapı Özellikleri

Bu ekranda yapı türü seçilmektedir. Villa, apartman veya ticari bina seçeneklerinden biri tercih edilerek hesaplama süreci özelleştirilmektedir.

![Yapı Özellikleri](screenshots/04_yapi_ozellikleri.png)

---

## Temel Bilgiler

Yapının toplam alanı, arsa büyüklüğü ve kat sayısı gibi temel bilgiler bu bölümde girilmektedir. Bu veriler maliyet hesaplamalarının temelini oluşturmaktadır.

![Temel Bilgiler](screenshots/05_temel_bilgiler.png)

---

## Kalite Seçimi

Kullanıcı ekonomik, standart veya premium kalite paketlerinden birini seçebilir. Seçilen kalite seviyesi toplam maliyet ve kullanılacak malzemeleri doğrudan etkilemektedir.

![Kalite Seçimi](screenshots/06_kalite_secimi.png)

---

## Malzeme Özelleştirme

Seçilen kalite paketine uygun malzemeler otomatik olarak önerilmektedir. Kullanıcı isterse bu malzemeleri inceleyebilir ve özel tercihler yapabilir.

![Malzeme Özelleştirme](screenshots/07_malzeme_ozellestirme.png)

---

## Sonuç Özeti

Girilen tüm bilgiler analiz edilerek tahmini toplam yapı maliyeti hesaplanmaktadır. Yapı özeti ve temel proje bilgileri kullanıcıya sunulmaktadır.

![Sonuç Özeti](screenshots/08_1_sonuc_ozeti.png)

---

## Ek Maliyet Analizi

Premium veya özel tercih edilen malzemeler için oluşabilecek ek maliyetler detaylı şekilde görüntülenebilmektedir.

![Ek Maliyet Analizi](screenshots/08_2_ek_maliyet_analizi.png)

---

## Yapı Maliyet Analizi

Oluşturulan rapor ekranında toplam maliyet, yapı bilgileri, tahmini yapım süresi ve dayanıklılık skoru gibi bilgiler kullanıcıya sunulmaktadır.

![Yapı Maliyet Analizi](screenshots/09_yapi_maliyet_analizi.png)

---

## Maliyet Dağılımı Grafiği

Toplam maliyetin hangi kalemlerden oluştuğu grafiksel olarak gösterilmektedir. Malzeme, işçilik, kaba inşaat ve tesisat giderleri ayrı ayrı analiz edilmektedir.

![Maliyet Dağılımı](screenshots/10_maliyet_dagilimi_grafigi.png)

---

## Kalite Paketleri Karşılaştırması

Aynı yapı için farklı kalite paketleri seçildiğinde oluşabilecek maliyet farkları karşılaştırmalı olarak gösterilmektedir.

![Kalite Paketleri Karşılaştırması](screenshots/11_kalite_paketleri_karsilastirmasi.png)

---

## Malzeme Grupları Analizi

Toplam maliyete en fazla etki eden malzeme grupları grafik yardımıyla analiz edilmektedir. Böylece kullanıcı bütçesini etkileyen temel kalemleri görebilmektedir.

![Malzeme Grupları Analizi](screenshots/12_malzeme_gruplari_analizi.png)

---

## Akıllı Analiz ve Rapor Kaydetme

Sistem tarafından oluşturulan analiz sonuçları kullanıcıya özet olarak sunulmaktadır. Kullanıcı raporu cihaz üzerinde kaydedebilmektedir.

![Akıllı Analiz](screenshots/13_akilli_analiz_ve_rapor_kaydetme.png)

---

## Rapor Kaydedildi

Rapor başarıyla kaydedildiğinde kullanıcıya bilgilendirme mesajı gösterilmektedir.

![Rapor Kaydedildi](screenshots/14_rapor_kaydedildi.png)

---

## Kayıtlı Raporlar

Daha önce oluşturulan maliyet analizleri cihaz üzerinde saklanmakta ve bu ekrandan tekrar görüntülenebilmektedir.

![Kayıtlı Raporlar](screenshots/15_kayitli_raporlar.png)

---

## Ayarlar

Uygulama hakkında bilgiler, sürüm detayları ve kullanım açıklamaları bu bölümde yer almaktadır.

![Ayarlar](screenshots/16_ayarlar.png)

---

# Uygulama Akışı

1. Yapı türü seçilir.
2. Temel bilgiler girilir.
3. Yapı özellikleri belirlenir.
4. Kalite paketi seçilir.
5. Malzemeler özelleştirilir.
6. Maliyet hesaplanır.
7. Grafik ve analizler oluşturulur.
8. Rapor kaydedilir.
9. Daha sonra raporlar ekranından tekrar görüntülenebilir.

---

# Öne Çıkan Özellikler

* Yapı maliyet hesaplama
* Kalite paketleri karşılaştırma
* Malzeme bazlı maliyet analizi
* Grafik destekli raporlama
* Dayanıklılık skoru hesaplama
* Akıllı analiz önerileri
* Yerel rapor kaydetme sistemi
* Modern mobil kullanıcı arayüzü

---

# Geliştirici

Muhammet Ali Furkan Karamert

Mersin Üniversitesi
Bilişim Sistemleri ve Teknolojileri

---

# Lisans

Bu proje eğitim ve akademik amaçlarla geliştirilmiştir.
