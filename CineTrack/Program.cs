using System;

class Program
{
    static void Main()
    {

        string[] filmKodlari = { "001", "002", "003", "004" };
        string[] filmAdlari = { "Yıldızlararası", "Başlangıç", "Prestij", "Coco" };
        string[] filmTurleri = { "Bilim Kurgu", "Bilim Kurgu", "Dram", "Animasyon" };
        double[] biletFiyatlari = { 200, 180, 150, 120 };
        int[] salonKapasiteleri = { 20, 25, 15, 30 };
        int[] satilanBiletler = { 0, 0, 0, 0 };
        double[] filmGelirleri = { 0, 0, 0, 0 };

        string[] rezervasyonKodlari = new string[100];
        string[] musteriAdlari = new string[100];
        int[] rezervasyonFilmIndeksleri = new int[100];
        int[] rezervasyonBiletAdetleri = new int[100];
        double[] rezervasyonTutarlari = new double[100];
        bool[] rezervasyonAktifMi = new bool[100];
        int rezervasyonSayisi = 0;

        bool devam = true;

        while (devam)
        {
            MenuGoster();
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    FilmleriListele(filmKodlari, filmAdlari, filmTurleri,
                        biletFiyatlari, salonKapasiteleri, satilanBiletler);
                    break;

                case "2":
                    {
                        if (rezervasyonSayisi >= rezervasyonKodlari.Length)
                        {
                            Console.WriteLine("HATA: Rezervasyon kapasitesi doldu.");
                            break;
                        }

                        string musteriAdi = MetinAl("Müşteri adı");
                        string musteriSoyadi = MetinAl("Müşteri soyadı");


                        int filmIndeksi = -1;
                        while (filmIndeksi == -1)
                        {
                            Console.Write("Film kodu: ");
                            string arananKod = Console.ReadLine().Trim();
                            filmIndeksi = FilmBul(filmKodlari, arananKod);

                            if (filmIndeksi == -1)
                            {
                                Console.WriteLine("HATA: Film bulunamadı.");
                            }
                        }

                        int kalanKoltuk = salonKapasiteleri[filmIndeksi] - satilanBiletler[filmIndeksi];

                        if (kalanKoltuk == 0)
                        {
                            Console.WriteLine("HATA: Bu filmde boş koltuk yok.");
                            break;
                        }
                        int biletAdedi = 0;
                        while (biletAdedi == 0)
                        {
                            Console.Write("Bilet adedi: ");
                            string adetGirisi = Console.ReadLine().Trim();

                            switch (adetGirisi)
                            {
                                case "1":
                                    biletAdedi = 1;
                                    break;
                                case "2":
                                    biletAdedi = 2;
                                    break;
                                case "3":
                                    biletAdedi = 3;
                                    break;
                                case "4":
                                    biletAdedi = 4;
                                    break;
                                case "5":
                                    biletAdedi = 5;
                                    break;
                                default:
                                    Console.WriteLine("HATA: 1-5 arasında bir değer giriniz.");
                                    break;
                            }

                            if (biletAdedi > kalanKoltuk)
                            {
                                Console.WriteLine("HATA: Yeterli boş koltuk yok.");
                                biletAdedi = 0;
                            }
                        }


                        Console.WriteLine();
                        Console.WriteLine("====== BİLET TÜRLERİ ======");
                        Console.WriteLine();
                        Console.WriteLine("T - Tam bilet");
                        Console.WriteLine("O - Öğrenci bileti");
                        Console.WriteLine("C - Çocuk bileti");
                        Console.WriteLine();

                        string turGirisi = "";
                        while (turGirisi != "T" && turGirisi != "O" && turGirisi != "C")
                        {
                            Console.Write("Bilet türünü seçiniz: ");
                            turGirisi = Console.ReadLine().Trim().ToUpper();

                            if (turGirisi != "T" && turGirisi != "O" && turGirisi != "C")
                            {
                                Console.WriteLine("HATA: Geçersiz bilet türü!");
                            }
                        }

                        char biletTuru = Convert.ToChar(turGirisi);
                        double birimFiyat = BiletFiyatiHesapla(biletFiyatlari[filmIndeksi], biletTuru);
                        Console.WriteLine();
                        Console.WriteLine("====== YİYECEK VE İÇECEK MENÜSÜ ======");
                        Console.WriteLine("0 - Menü istemiyorum (0 TL)");
                        Console.WriteLine("1 - Küçük patlamış mısır (60 TL)");
                        Console.WriteLine("2 - Patlamış mısır + içecek (100 TL)");
                        Console.WriteLine("3 - Büyük patlamış mısır + içecek (150 TL)");

                        string menuSecimi = "";
                        while (menuSecimi != "0" && menuSecimi != "1" && menuSecimi != "2" && menuSecimi != "3")
                        {
                            Console.Write("Menü seçiminiz: ");
                            menuSecimi = Console.ReadLine().Trim();

                            if (menuSecimi != "0" && menuSecimi != "1" && menuSecimi != "2" && menuSecimi != "3")
                            {
                                Console.WriteLine("HATA: Geçersiz menü seçimi!");
                            }
                        }

                        double menuToplami = MenuUcretiHesapla(menuSecimi, biletAdedi);
                        double menuBirimFiyati = menuToplami / biletAdedi;

                        int menuAdedi = 0;

                        if (menuSecimi != "0")
                        {
                            menuAdedi = biletAdedi;
                        }

                        Console.WriteLine("Menü adedi: " + menuAdedi);
                        Console.WriteLine("Birim menü fiyatı: " + menuBirimFiyati.ToString("F2") + " TL");
                        Console.WriteLine("Toplam menü ücreti: " + menuToplami.ToString("F2") + " TL");

                        double normalToplam = biletFiyatlari[filmIndeksi] * biletAdedi;
                        double biletToplami = birimFiyat * biletAdedi;
                        double indirimTutari = normalToplam - biletToplami;
                        double genelToplam = biletToplami + menuToplami;

                        Console.WriteLine();
                        Console.WriteLine("Normal bilet toplamı: " + normalToplam.ToString("F2") + " TL");
                        Console.WriteLine("Bilet indirimi: -" + indirimTutari.ToString("F2") + " TL");
                        Console.WriteLine("İndirimli bilet toplamı: " + biletToplami.ToString("F2") + " TL");
                        Console.WriteLine("Menü toplamı: " + menuToplami.ToString("F2") + " TL");
                        Console.WriteLine("Genel toplam: " + genelToplam.ToString("F2") + " TL");

                        if (!OnayAl("Satış işlemini onaylıyor musunuz?"))
                        {
                            Console.WriteLine("Satış işlemi iptal edildi.");
                            break;
                        }

                        string rezervasyonKodu = "R" + (rezervasyonSayisi + 1);

                        rezervasyonKodlari[rezervasyonSayisi] = rezervasyonKodu;
                        musteriAdlari[rezervasyonSayisi] = musteriAdi + " " + musteriSoyadi;
                        rezervasyonFilmIndeksleri[rezervasyonSayisi] = filmIndeksi;
                        rezervasyonBiletAdetleri[rezervasyonSayisi] = biletAdedi;
                        rezervasyonTutarlari[rezervasyonSayisi] = genelToplam;
                        rezervasyonAktifMi[rezervasyonSayisi] = true;

                        satilanBiletler[filmIndeksi] += biletAdedi;
                        filmGelirleri[filmIndeksi] += genelToplam;
                        rezervasyonSayisi++;

                        BiletFisiYazdir(rezervasyonKodu, musteriAdi + " " + musteriSoyadi,
                            filmAdlari[filmIndeksi], biletTuru, biletAdedi,
                            normalToplam, indirimTutari, biletToplami,
                            menuToplami, genelToplam);
                        break;
                    }
                case "3":
                    {
                        Console.WriteLine();
                        Console.WriteLine("======= REZERVASYON İPTALİ =======");
                        Console.Write("Rezervasyon kodunuz: ");
                        string arananKod = Console.ReadLine().Trim().ToUpper();

                        int indeks = RezervasyonBul(rezervasyonKodlari, rezervasyonSayisi, arananKod);

                        if (indeks == -1)
                        {
                            Console.WriteLine("HATA: Rezervasyon bulunamadı.");
                            break;
                        }

                        if (!rezervasyonAktifMi[indeks])
                        {
                            Console.WriteLine("HATA: Bu rezervasyon daha önce iptal edilmiş.");
                            break;
                        }

                        int filmIndeksi = rezervasyonFilmIndeksleri[indeks];

                        Console.WriteLine("Müşteri: " + musteriAdlari[indeks]);
                        Console.WriteLine("Film: " + filmAdlari[filmIndeksi]);
                        Console.WriteLine("Bilet adedi: " + rezervasyonBiletAdetleri[indeks]);
                        Console.WriteLine("İade edilecek tutar: " + rezervasyonTutarlari[indeks].ToString("F2") + " TL");

                        if (OnayAl("İptal işlemini onaylıyor musunuz?"))
                        {
                            rezervasyonAktifMi[indeks] = false;
                            satilanBiletler[filmIndeksi] -= rezervasyonBiletAdetleri[indeks];
                            filmGelirleri[filmIndeksi] -= rezervasyonTutarlari[indeks];
                            Console.WriteLine("Rezervasyon iptal edildi.");
                        }
                        else
                        {
                            Console.WriteLine("İptal işleminden vazgeçildi.");
                        }

                        break;
                    }

                case "4":
                    Console.WriteLine();
                    Console.WriteLine("======= SALON DOLULUK DURUMU =======");

                    for (int i = 0; i < filmKodlari.Length; i++)
                    {
                        SalonDurumuGoster(filmAdlari[i], satilanBiletler[i], salonKapasiteleri[i]);
                    }
                    break;
                case "5":
                    FilmAdlariniListele(filmAdlari);
                    FilmTuruneGoreAra(filmKodlari, filmAdlari, filmTurleri);
                    break;
                case "6":
                    GunlukRaporGoster(filmAdlari, salonKapasiteleri, satilanBiletler,
                        filmGelirleri, rezervasyonAktifMi, rezervasyonSayisi);
                    break;
                case "7":
                    devam = false;
                    break;
                default:
                    Console.WriteLine("HATA: Geçersiz seçim!");
                    break;
            }
        }
    }

    static void MenuGoster()
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("          CINETRACK SİNEMA SİSTEMİ");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("1 - Gösterimdeki filmleri listele");
        Console.WriteLine("2 - Bilet satın al");
        Console.WriteLine("3 - Bilet iptal et");
        Console.WriteLine("4 - Salon doluluk durumunu görüntüle");
        Console.WriteLine("5 - Film türüne göre arama yap");
        Console.WriteLine("6 - Günlük satış raporu");
        Console.WriteLine("7 - Programdan çıkış");
        Console.WriteLine();
        Console.Write("Seçiminiz: ");
    }

    static void FilmleriListele(string[] kodlar, string[] adlar, string[] turler,
        double[] fiyatlar, int[] kapasiteler, int[] satilanlar)
    {
        Console.WriteLine();
        Console.WriteLine("========== GÖSTERİMDEKİ FİLMLER ==========");

        for (int i = 0; i < kodlar.Length; i++)
        {
            int kalanKoltuk = kapasiteler[i] - satilanlar[i];

            Console.WriteLine();
            Console.WriteLine("Film Kodu: " + kodlar[i]);
            Console.WriteLine("Film Adı: " + adlar[i]);
            Console.WriteLine("Tür: " + turler[i]);
            Console.WriteLine("Bilet Fiyatı: " + fiyatlar[i].ToString("F2") + " TL");
            Console.WriteLine("Salon Kapasitesi: " + kapasiteler[i]);
            Console.WriteLine("Kalan Koltuk: " + kalanKoltuk);
            Console.WriteLine();
            Console.WriteLine("-----------------------------------------");
        }
    }
    static int FilmBul(string[] filmKodlari, string arananKod)
    {
        for (int i = 0; i < filmKodlari.Length; i++)
        {
            if (filmKodlari[i] == arananKod)
            {
                return i;
            }
        }

        return -1;
    }
    static double BiletFiyatiHesapla(double normalFiyat, char biletTuru)
    {
        double indirimOrani = 0;

        switch (biletTuru)
        {
            case 'T':
                indirimOrani = 0;
                break;
            case 'O':
                indirimOrani = 0.25;
                break;
            case 'C':
                indirimOrani = 0.40;
                break;
        }

        return normalFiyat - (normalFiyat * indirimOrani);
    }
    static double MenuUcretiHesapla(string menuSecimi, int biletAdedi)
    {
        double birimFiyat = 0;

        switch (menuSecimi)
        {
            case "1":
                birimFiyat = 60;
                break;
            case "2":
                birimFiyat = 100;
                break;
            case "3":
                birimFiyat = 150;
                break;
        }

        return birimFiyat * biletAdedi;
    }
    static void BiletFisiYazdir(string kod, string musteri, string film, char biletTuru,
    int adet, double normalToplam, double indirim, double biletToplami,
    double menuToplami, double genelToplam)
    {
        string turAdi = "";
        string indirimYazisi = "";

        switch (biletTuru)
        {
            case 'T':
                turAdi = "Tam";
                indirimYazisi = "Tam bilet indirimi (%0)";
                break;
            case 'O':
                turAdi = "Öğrenci";
                indirimYazisi = "Öğrenci indirimi (%25)";
                break;
            case 'C':
                turAdi = "Çocuk";
                indirimYazisi = "Çocuk indirimi (%40)";
                break;
        }

        Console.WriteLine();
        Console.WriteLine("============ CINETRACK SİNEMA ============");
        Console.WriteLine("Bilet Satış Fişi");
        Console.WriteLine("Rezervasyon kodu: " + kod);
        Console.WriteLine("Müşteri: " + musteri);
        Console.WriteLine("Film: " + film);
        Console.WriteLine("Bilet türü: " + turAdi);
        Console.WriteLine("Bilet adedi: " + adet + " adet");
        Console.WriteLine("Normal bilet toplamı: " + normalToplam.ToString("F2") + " TL");
        Console.WriteLine(indirimYazisi + ": -" + indirim.ToString("F2") + " TL");
        Console.WriteLine("Bilet toplamı: " + biletToplami.ToString("F2") + " TL");
        Console.WriteLine("Yiyecek ve içecek: " + menuToplami.ToString("F2") + " TL");
        Console.WriteLine("Ödenen tutar: " + genelToplam.ToString("F2") + " TL");
        Console.WriteLine("İyi seyirler dileriz.");
        Console.WriteLine("==========================================");
    }
    static int RezervasyonBul(string[] kodlar, int rezervasyonSayisi, string arananKod)
    {
        for (int i = 0; i < rezervasyonSayisi; i++)
        {
            if (kodlar[i] == arananKod)
            {
                return i;
            }
        }

        return -1;
    }
    static double DolulukHesapla(int satilanBilet, int kapasite)
    {
        return (double)satilanBilet / kapasite * 100;
    }

    static void SalonDurumuGoster(string filmAdi, int satilanBilet, int kapasite)
    {
        Console.WriteLine();
        Console.WriteLine("Film: " + filmAdi);
        Console.WriteLine();
        Console.WriteLine("  PERDE");
        Console.WriteLine();

        for (int koltuk = 1; koltuk <= kapasite; koltuk++)
        {
            if (koltuk <= satilanBilet)
            {
                Console.Write("X ");
            }
            else
            {
                Console.Write("O ");
            }

            if (koltuk % 5 == 0)
            {
                Console.WriteLine();
            }
        }

        Console.WriteLine();
        Console.WriteLine("Toplam kapasite: " + kapasite);
        Console.WriteLine("Satılan koltuk: " + satilanBilet);
        Console.WriteLine("Boş koltuk: " + (kapasite - satilanBilet));
        Console.WriteLine("Doluluk oranı: %" + DolulukHesapla(satilanBilet, kapasite).ToString("F0"));
    }
    static void FilmAdlariniListele(string[] adlar)
    {
        Console.WriteLine();
        Console.WriteLine("Gösterimdeki filmler:");

        foreach (string ad in adlar)
        {
            Console.WriteLine("- " + ad);
        }
    }

    static void FilmTuruneGoreAra(string[] kodlar, string[] adlar, string[] turler)
    {
        Console.WriteLine();
        Console.WriteLine("1 - Bilim Kurgu");
        Console.WriteLine("2 - Dram");
        Console.WriteLine("3 - Animasyon");

        string secilenTur = "";
        string baslik = "";

        while (secilenTur == "")
        {
            Console.Write("Tür seçiniz: ");
            string secim = Console.ReadLine().Trim();

            switch (secim)
            {
                case "1":
                    secilenTur = "Bilim Kurgu";
                    baslik = "BİLİM KURGU";
                    break;
                case "2":
                    secilenTur = "Dram";
                    baslik = "DRAM";
                    break;
                case "3":
                    secilenTur = "Animasyon";
                    baslik = "ANİMASYON";
                    break;
                default:
                    Console.WriteLine("HATA: Geçersiz tür seçimi!");
                    break;
            }
        }

        Console.WriteLine();
        Console.WriteLine("======= " + baslik + " FİLMLERİ =======");

        int bulunanSayisi = 0;

        for (int i = 0; i < turler.Length; i++)
        {
            if (turler[i] == secilenTur)
            {
                Console.WriteLine(kodlar[i] + " - " + adlar[i]);
                bulunanSayisi++;
            }
        }

        Console.WriteLine("Bulunan film sayısı: " + bulunanSayisi);
    }
    static void GunlukRaporGoster(string[] adlar, int[] kapasiteler, int[] satilanlar,
    double[] gelirler, bool[] aktifMi, int rezervasyonSayisi)
    {
        int aktifSayisi = 0;

        for (int i = 0; i < rezervasyonSayisi; i++)
        {
            if (aktifMi[i])
            {
                aktifSayisi++;
            }
        }

        int toplamBilet = 0;
        double toplamGelir = 0;
        int enCokSatanIndeks = 0;
        int enCokGelirIndeks = 0;

        for (int i = 0; i < adlar.Length; i++)
        {
            toplamBilet += satilanlar[i];
            toplamGelir += gelirler[i];

            if (satilanlar[i] > satilanlar[enCokSatanIndeks])
            {
                enCokSatanIndeks = i;
            }

            if (gelirler[i] > gelirler[enCokGelirIndeks])
            {
                enCokGelirIndeks = i;
            }
        }

        Console.WriteLine();
        Console.WriteLine("======= GÜNLÜK SİNEMA SATIŞ RAPORU =======");
        Console.WriteLine("Toplam oluşturulan rezervasyon: " + rezervasyonSayisi);
        Console.WriteLine("Aktif rezervasyon: " + aktifSayisi);
        Console.WriteLine("İptal edilen rezervasyon: " + (rezervasyonSayisi - aktifSayisi));
        Console.WriteLine("Satılan aktif bilet: " + toplamBilet);
        Console.WriteLine("Net toplam gelir: " + toplamGelir.ToString("F2") + " TL");

        if (aktifSayisi > 0)
        {
            double ortalama = toplamGelir / aktifSayisi;
            Console.WriteLine("Ortalama rezervasyon geliri: " + ortalama.ToString("F2") + " TL");
        }
        else
        {
            Console.WriteLine("Aktif rezervasyon yok, ortalama hesaplanmadı.");
        }

        if (toplamBilet > 0)
        {
            Console.WriteLine("En çok bilet satılan film: " + adlar[enCokSatanIndeks]);
            Console.WriteLine("En yüksek gelir elde edilen film: " + adlar[enCokGelirIndeks]);
        }
        else
        {
            Console.WriteLine("Henüz aktif bilet satışı yok.");
        }

        Console.WriteLine();
        Console.WriteLine("Filmlere göre satış ve doluluk:");

        for (int i = 0; i < adlar.Length; i++)
        {
            double doluluk = DolulukHesapla(satilanlar[i], kapasiteler[i]);
            Console.WriteLine(adlar[i] + ": " + satilanlar[i] + "/" + kapasiteler[i] +
                " koltuk (%" + doluluk.ToString("F0") + ")");
        }
    }
    static string MetinAl(string alanAdi)
    {
        string metin = "";
        while (metin == "")
        {
            Console.Write(alanAdi + ": ");
            metin = Console.ReadLine().Trim();

            if (metin == "")
            {
                Console.WriteLine("HATA: " + alanAdi + " boş bırakılamaz.");
            }
        }
        return metin;
    }
    static bool OnayAl(string soru)
    {
        string cevap = "";
        while (cevap != "E" && cevap != "H")
        {
            Console.Write(soru + " (E/H): ");
            cevap = Console.ReadLine().Trim().ToUpper();

            if (cevap != "E" && cevap != "H")
            {
                Console.WriteLine("HATA: Lütfen E veya H giriniz.");
            }
        }
        return cevap == "E";
    }
}