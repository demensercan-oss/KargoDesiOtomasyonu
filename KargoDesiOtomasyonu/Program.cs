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

        static void KargoEkle()
        {
            Console.WriteLine("Kargo ekleme modülü bir sonraki aşamada eklenecek.");
        }

        static void KargolariListele()
        {
            Console.WriteLine("Listeleme modülü ekip arkadaşı tarafından eklenecek.");
        }

        static void KargoAra()
        {
            Console.WriteLine("Arama modülü ekip arkadaşı tarafından eklenecek.");
        }

        static void UcretleriSirala()
        {
            Console.WriteLine("Sıralama modülü ekip arkadaşı tarafından eklenecek.");
        }
    }
}
