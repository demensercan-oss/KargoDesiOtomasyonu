using System;

namespace KargoDesiOtomasyonu
{
    class Program
    {
        // Sınıf düzeyi sabitler ve diziler
        const int MAX_KAYIT = 50;
        const double DESI_BOLENI = 3000.0;

        static string[] takipNolar = new string[MAX_KAYIT];
        static string[] gondericiler = new string[MAX_KAYIT];
        static string[] alicilar = new string[MAX_KAYIT];
        static string[] paketSiniflari = new string[MAX_KAYIT];
        static double[] ucretler = new double[MAX_KAYIT];
        static int kayitSayisi = 0;

        static void Main(string[] args)
        {
            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n=== KARGO DESİ VE ÜCRET HESAPLAMA OTOMASYONU ===");
                Console.WriteLine("1 - Yeni Kargo Kaydı ve Ücret Hesapla");
                Console.WriteLine("2 - Tüm Kargoları Listele");
                Console.WriteLine("3 - Takip No veya Alıcı Adı ile Kargo Ara");
                Console.WriteLine("4 - Kargo Ücretlerini Küçükten Büyüğe Sırala");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = (Console.ReadLine() ?? "").Trim();

                switch (secim)
                {
                    case "1":
                        KargoEkle();
                        break;
                    case "2":
                        KargolariListele();
                        break;
                    case "3":
                        KargoAra();
                        break;
                    case "4":
                        UcretleriSirala();
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Hatalı seçim! Lütfen 0 ile 4 arasında bir sayı girin.");
                        break;
                }
            }
        }

        // ============================================================
        // 1. ÜYE BÖLÜMÜ: Doğrulama, Desi Hesabı ve Kargo Ekleme
        // ============================================================

        static double PozitifSayiAl(string mesaj)
        {
            double deger;
            while (true)
            {
                Console.Write(mesaj);
                string giris = Console.ReadLine() ?? "";

                if (double.TryParse(giris, out deger) && deger > 0)
                {
                    return deger;
                }
                Console.WriteLine("Hata: Lütfen sıfırdan büyük geçerli bir sayı girin!");
            }
        }

        static int AktarmaSayisiAl(string mesaj)
        {
            int deger;
            while (true)
            {
                Console.Write(mesaj);
                string giris = Console.ReadLine() ?? "";

                if (int.TryParse(giris, out deger) && deger >= 0)
                {
                    return deger;
                }
                Console.WriteLine("Hata: Lütfen 0 veya daha büyük bir tam sayı girin!");
            }
        }

        static double DesiHesapla(double en, double boy, double yukseklik)
        {
            return (en * boy * yukseklik) / DESI_BOLENI;
        }

        static string PaketSinifiBelirle(double desi)
        {
            if (desi <= 5)
                return "Küçük";
            else if (desi <= 15)
                return "Orta";
            else
                return "Büyük";
        }

        static double TabanUcretGetir(string paketSinifi)
        {
            switch (paketSinifi)
            {
                case "Küçük": return 80.0;
                case "Orta":  return 150.0;
                case "Büyük": return 250.0;
                default:      return 80.0;
            }
        }

        static void KargoEkle()
        {
            if (kayitSayisi >= MAX_KAYIT)
            {
                Console.WriteLine("Kayıt kapasitesi doldu!");
                return;
            }

            Console.Write("Gönderici Adı Soyadı: ");
            string gonderici = (Console.ReadLine() ?? "").Trim();

            Console.Write("Alıcı Adı Soyadı: ");
            string alici = (Console.ReadLine() ?? "").Trim();

            double en = PozitifSayiAl("Paket Eni (cm): ");
            double boy = PozitifSayiAl("Paket Boyu (cm): ");
            double yukseklik = PozitifSayiAl("Paket Yüksekliği (cm): ");
            int aktarmaSayisi = AktarmaSayisiAl("Aktarma Bölgesi Sayısı (0, 1, 2...): ");

            double desi = DesiHesapla(en, boy, yukseklik);
            string sinif = PaketSinifiBelirle(desi);
            double tabanUcret = TabanUcretGetir(sinif);

            double aktarmaUcreti = AktarmaUcretiHesapla(aktarmaSayisi);
            double toplamUcret = tabanUcret + aktarmaUcreti;

            string takipNo = "KRG" + (1001 + kayitSayisi);

            takipNolar[kayitSayisi] = takipNo;
            gondericiler[kayitSayisi] = gonderici;
            alicilar[kayitSayisi] = alici;
            paketSiniflari[kayitSayisi] = sinif;
            ucretler[kayitSayisi] = toplamUcret;
            kayitSayisi++;

            Console.WriteLine("\n--- Kargo Kaydedildi ---");
            Console.WriteLine($"Takip No       : {takipNo}");
            Console.WriteLine($"Desi / Sınıf   : {desi:F2} desi ({sinif} Paket)");
            Console.WriteLine($"Taban Ücret    : {tabanUcret:F2} TL");
            Console.WriteLine($"Aktarma Ücreti : {aktarmaUcreti:F2} TL");
            Console.WriteLine($"TOPLAM ÜCRET   : {toplamUcret:F2} TL");
        }

        // ============================================================
        // 2. ÜYE BÖLÜMÜ: Recursive Aktarma Ücreti, Listeleme, Arama, Sıralama
        // ============================================================

        static double AktarmaUcretiHesapla(int aktarmaSayisi)
        {
            if (aktarmaSayisi <= 0)
                return 0;

            // Her aktarma bölgesi kademeli olarak ek ücret oluşturur (1. bölge 20 TL, 2. bölge +40 TL...)
            return (aktarmaSayisi * 20.0) + AktarmaUcretiHesapla(aktarmaSayisi - 1);
        }

        static void KargolariListele()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Henüz kayıtlı kargo bulunmamaktadır.");
                return;
            }

            Console.WriteLine("\n--- KAYITLI TÜM KARGOLAR ---");
            for (int i = 0; i < kayitSayisi; i++)
            {
                Console.WriteLine($"{i + 1}. {takipNolar[i]} | Gönderici: {gondericiler[i]} | Alıcı: {alicilar[i]} | Sınıf: {paketSiniflari[i]} | Ücret: {ucretler[i]:F2} TL");
            }
        }

        static void KargoAra()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Arama yapılacak kargo kaydı bulunmamaktadır.");
                return;
            }

            Console.Write("Aranacak Takip No veya Alıcı Adı: ");
            string aranan = (Console.ReadLine() ?? "").Trim().ToLower();

            if (string.IsNullOrEmpty(aranan))
            {
                Console.WriteLine("Lütfen boş olmayan bir arama kelimesi girin.");
                return;
            }

            bool bulundu = false;
            Console.WriteLine("\n--- ARAMA SONUÇLARI ---");
            for (int i = 0; i < kayitSayisi; i++)
            {
                if (takipNolar[i].ToLower().Contains(aranan) || alicilar[i].ToLower().Contains(aranan))
                {
                    Console.WriteLine($"{takipNolar[i]} | Gönderici: {gondericiler[i]} | Alıcı: {alicilar[i]} | Sınıf: {paketSiniflari[i]} | Ücret: {ucretler[i]:F2} TL");
                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine("Eşleşen kargo kaydı bulunamadı.");
            }
        }

        static void UcretleriSirala()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Sıralanacak kargo kaydı bulunmamaktadır.");
                return;
            }

            double[] siraliUcretler = new double[kayitSayisi];
            Array.Copy(ucretler, siraliUcretler, kayitSayisi);
            Array.Sort(siraliUcretler);

            Console.WriteLine("\n--- KARGO ÜCRETLERİ (KÜÇÜKTEN BÜYÜĞE) ---");
            int sira = 1;
            foreach (double ucret in siraliUcretler)
            {
                Console.WriteLine($"{sira}. {ucret:F2} TL");
                sira++;
            }
        }
    }
}
