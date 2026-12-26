# CineTrack - Sinema Rezervasyon ve Salon Yönetim Sistemi

## Proje Hakkında
CineTrack; film listeleme, bilet satışı, rezervasyon iptali, salon doluluk takibi ve satış raporu yapan bir C# konsol uygulamasıdır. Bilgiler program çalıştığı sürece dizilerde tutulur.

## Projenin Amacı
Dizilerle birden fazla kaydı yönetmek ve metotlarla düzenli, tekrar kullanılabilir kod yazmayı öğrenmek.

## Kullanılan Teknolojiler ve C# Konuları
- C# ve .NET konsol uygulaması
- string, int, double, char, bool ve veri tipi dönüşümleri
- Aritmetik ve mantıksal operatörler
- if / else if / else, switch-case
- for, while, foreach
- Diziler
- Parametre alan ve değer döndüren metotlar

## Uygulamanın Özellikleri
- Gösterimdeki filmleri listeleme
- Bilet satın alma ve satış fişi
- Rezervasyon iptali
- Salon doluluk grafiği (X: dolu, O: boş)
- Film türüne göre arama
- Günlük satış raporu
- En fazla 100 rezervasyon

## Filmler
| Kod | Film | Tür | Fiyat | Kapasite |
|---|---|---|---|---|
| 001 | Yıldızlararası | Bilim Kurgu | 200 TL | 20 |
| 002 | Başlangıç | Bilim Kurgu | 180 TL | 25 |
| 003 | Prestij | Dram | 150 TL | 15 |
| 004 | Coco | Animasyon | 120 TL | 30 |

## Bilet Fiyatlandırma ve İndirim Sistemi
| Kod | Bilet Türü | İndirim |
|---|---|---|
| T | Tam | %0 |
| O | Öğrenci | %25 |
| C | Çocuk | %40 |

| Kod | Yiyecek ve İçecek Menüsü | Kişi Başı |
|---|---|---|
| 0 | Menü yok | 0 TL |
| 1 | Küçük patlamış mısır | 60 TL |
| 2 | Patlamış mısır + içecek | 100 TL |
| 3 | Büyük patlamış mısır + içecek | 150 TL |

Tek işlemde 1-5 bilet alınabilir.

## Metotların Görevleri
| Metot | Görevi |
|---|---|
| MenuGoster | Ana menüyü yazdırır |
| FilmleriListele | Film bilgilerini listeler |
| FilmBul | Film indeksini döndürür |
| FilmAdlariniListele | foreach ile film adlarını gösterir |
| BiletFiyatiHesapla | İndirimli birim fiyatı döndürür |
| MenuUcretiHesapla | Yiyecek ve içecek ücretini hesaplar |
| RezervasyonBul | Rezervasyon indeksini döndürür |
| DolulukHesapla | Doluluk oranını döndürür |
| SalonDurumuGoster | Koltuk grafiğini oluşturur |
| BiletFisiYazdir | Satış fişini yazdırır |
| FilmTuruneGoreAra | Türe göre listeleme yapar |
| GunlukRaporGoster | Günlük istatistikleri gösterir |
| MetinAl | Boş olmayan metin girişi alır |
| OnayAl | E/H onayı alır, true veya false döndürür |

## Gerçek Konsol Çıktıları

### Ana Menü
```
========================================
          CINETRACK SİNEMA SİSTEMİ
========================================

1 - Gösterimdeki filmleri listele
2 - Bilet satın al
3 - Bilet iptal et
4 - Salon doluluk durumunu görüntüle
5 - Film türüne göre arama yap
6 - Günlük satış raporu
7 - Programdan çıkış

Seçiminiz:
```

### Bilet Satış Fişi
```
============ CINETRACK SİNEMA ============
Bilet Satış Fişi
Rezervasyon kodu: R1
Müşteri: Feyzanur Yılmaz
Film: Yıldızlararası
Bilet türü: Öğrenci
Bilet adedi: 3 adet
Normal bilet toplamı: 600,00 TL
Öğrenci indirimi (%25): -150,00 TL
Bilet toplamı: 450,00 TL
Yiyecek ve içecek: 300,00 TL
Ödenen tutar: 750,00 TL
İyi seyirler dileriz.
==========================================
```

### Salon Doluluk Durumu
```
======= SALON DOLULUK DURUMU =======

Film: Yıldızlararası

  PERDE

X X X O O 
O O O O O 
O O O O O 
O O O O O 

Toplam kapasite: 20
Satılan koltuk: 3
Boş koltuk: 17
Doluluk oranı: %15

Film: Başlangıç

  PERDE

O O O O O 
O O O O O 
O O O O O 
O O O O O 
O O O O O 

Toplam kapasite: 25
Satılan koltuk: 0
Boş koltuk: 25
Doluluk oranı: %0

Film: Prestij

  PERDE

O O O O O 
O O O O O 
O O O O O 

Toplam kapasite: 15
Satılan koltuk: 0
Boş koltuk: 15
Doluluk oranı: %0

Film: Coco

  PERDE

O O O O O 
O O O O O 
O O O O O 
O O O O O 
O O O O O 
O O O O O 

Toplam kapasite: 30
Satılan koltuk: 0
Boş koltuk: 30
Doluluk oranı: %0
```

### Günlük Satış Raporu
```
======= GÜNLÜK SİNEMA SATIŞ RAPORU =======
Toplam oluşturulan rezervasyon: 1
Aktif rezervasyon: 1
İptal edilen rezervasyon: 0
Satılan aktif bilet: 3
Net toplam gelir: 750,00 TL
Ortalama rezervasyon geliri: 750,00 TL
En çok bilet satılan film: Yıldızlararası
En yüksek gelir elde edilen film: Yıldızlararası

Filmlere göre satış ve doluluk:
Yıldızlararası: 3/20 koltuk (%15)
Başlangıç: 0/25 koltuk (%0)
Prestij: 0/15 koltuk (%0)
Coco: 0/30 koltuk (%0)
```

## Test Senaryoları ve Sonuçları
| Senaryo | Beklenen Sonuç | Durum |
|---|---|---|
| Film kodu 001 | Doğru film bulunur | Geçti |
| Olmayan film kodu | Hata mesajı | Geçti |
| Ada sadece boşluk | Reddedilir | Geçti |
| Bilet adedi -3 | Reddedilir | |
| Bilet adedi 6 | Reddedilir | Geçti |
| Bilet adedine harf | Reddedilir, program kapanmaz | Geçti |
| 2 boş koltukta 3 bilet | Engellenir | |
| Bilet türü "o" | Öğrenci indirimi uygulanır | Geçti |
| Bilet türü "Öğrenci" | Reddedilir | Geçti |
| Satış onayında geçersiz cevap | Tekrar sorulur | Geçti |
| Satış onayında H | Diziler değişmez | |
| Geçerli rezervasyon iptali | Koltuk ve gelir güncellenir | |
| Aynı rezervasyonun tekrar iptali | Engellenir | |
| Olmayan rezervasyon iptali | Hata mesajı | |
| Boş günlük rapor | Sıfıra bölme olmaz | Geçti |
| 100 rezervasyona ulaşılması | Yeni kayıt engellenir | |
| Tüm rezervasyonların iptali | Gelir ve aktif bilet 0 | |

## Projenin Çalıştırılması
1. Depoyu bilgisayarına indir.
2. Projeyi Visual Studio ile aç ve F5 tuşuna bas.
3. Alternatif olarak proje klasöründe `dotnet run` komutunu çalıştır.

## Projeden Öğrenilenler
- Paralel dizilerde aynı indeksle ilişkili bilgilere erişmek
- Kodu parametreli ve değer döndüren metotlara ayırmak
- Kullanıcı girişlerini kontrol etmek
- Döngülerle hesaplama yapmak ve grafik oluşturmak
- Satış onaylanmadan verileri güncellememek
