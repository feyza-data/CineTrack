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
(Çıktıyı buraya yapıştır)
```

### Bilet Satış Fişi
```
(Çıktıyı buraya yapıştır)
```

### Salon Doluluk Durumu
```
(Çıktıyı buraya yapıştır)
```

### Günlük Satış Raporu
```
(Çıktıyı buraya yapıştır)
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
