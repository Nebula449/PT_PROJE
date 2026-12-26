using System;

class Program
{
    static string[] plakalar = new string[50];
    static string[] musteriler = new string[50];
    static double[] tutarlar = new double[50];
    static int kayitSayisi = 0;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string secim = "";
        while (secim != "0")
        {
            Console.WriteLine("Araç Kiralama Sistemi");
            Console.WriteLine("1. Araç Kirala");
            Console.WriteLine("2. Kayıtları Listele");
            Console.WriteLine("3. Ara");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçiminizi yapınız: ");
            secim = Console.ReadLine();
            // alt tarafa kod yazmayın  burdan seçim  yapılıyor benim gibi metod oluşturup çağırabilirsiniz
            switch (secim)
            {
                case "1":
                    AracKayit();     
                    break;
                case "2":
                    AracListele();
                    break;
                case "3":
                    Ara();
                    break;
                case "0":
                    Console.WriteLine("Programdan çıkılıyor...");
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim! Lütfen tekrar deneyin.");
                    break;
            }
        }
    }

    static void AracKayit()
    {
        if (kayitSayisi >= 50)
        {
            Console.WriteLine("Kayıt kapasitesi doldu. Yeni kayıt eklenemez.");
            return;
        }
        Console.Write("Plaka giriniz: ");

        string plaka = Console.ReadLine();

        Console.Write("Müşteri adını giriniz: ");
        string musteri = Console.ReadLine();


        Console.Write("Araç(1-Ekonomik 2-Sedan 3-SUV 4-Motosiklet): ");
        string aracTipi = Console.ReadLine();

        double fiyat = 0;
        switch(aracTipi)
        {
            case "1":
                fiyat = 1000;
                break;
            case "2":
                fiyat = 1500;
                break;
            case "3":
                fiyat = 2000;
                break;
            case "4":
                fiyat = 700;
                break;
            default:
                Console.WriteLine("Geçersiz araç tipi!");
                return;
        }
        int gün = 0;
        while (gün <= 0 )
        {
            Console.Write("Kaç gün kiralanacak?: ");
            int.TryParse(Console.ReadLine(), out gün);
        }
        double sigorta = 0;
        Console.Write("Sigorta yaptırmak ister misiniz? (E/H): ");
        string cevap = Console.ReadLine().ToUpper();
        if (cevap == "E")
        {
            sigorta = 500;
        }
        else if (cevap == "H")
        {
            sigorta = 0;
        }
        else if (cevap != "H")
        {
            Console.WriteLine("Geçersiz cevap! Sigorta yaptırılmadı.");
        }

        double kira = fiyat * gün ;

        double indirim = 0;
        if (gün >=10)
        {
            indirim = kira * 0.10;
        }
        double netkira = kira + sigorta - indirim;

        Console.WriteLine($"Günlük fiyat: {fiyat} TL");
        Console.WriteLine($"Sigorta farkı: {sigorta} TL");
        Console.WriteLine($"İndirim: {indirim} TL");
        Console.WriteLine($"Net tutar: {netkira} TL");

        plakalar[kayitSayisi] = plaka;
        musteriler[kayitSayisi] = musteri;
        tutarlar[kayitSayisi] = netkira;    
        kayitSayisi++;
    }

    static void AracListele()
    {
        if (kayitSayisi == 0)
        {
            Console.WriteLine("Henüz kayıt yok.");
            return;
        }

        Console.WriteLine("Kayıtlı Araçlar:");

        double[] siraliTutar = new double[kayitSayisi];
        int[] kayitNo = new int[kayitSayisi];

        for (int i = 0; i < kayitSayisi; i++)
        {
            siraliTutar[i] = tutarlar[i];
            kayitNo[i] = i;
        }

        Array.Sort(siraliTutar, kayitNo);

        for (int i = 0; i < kayitSayisi; i++)
        {
            int no = kayitNo[i];
            Console.WriteLine($"{plakalar[no]} - {musteriler[no]} - {tutarlar[no]} TL");
        }

        Console.WriteLine($"Toplam gelir: {ToplamGelir(0)} TL");
    }

    // Kayıtların tutarlarını kendini çağırarak toplar
    static double ToplamGelir(int i)
    {
        if (i >= kayitSayisi)
        {
            return 0;
        }
        return tutarlar[i] + ToplamGelir(i + 1);
    }

    static void Ara()
    {
        if (kayitSayisi == 0)
        {
            Console.WriteLine("Henüz kayıt yok.");
            return;
        }

       
        Console.Write("Aranacak kelimeyi giriniz: ");
        string aranan = Console.ReadLine().ToUpper();
        bool bulundu = false;

        for (int i = 0; i < kayitSayisi; i++)
        {
            
            if (plakalar[i].ToUpper().Contains(aranan) || musteriler[i].ToUpper().Contains(aranan))
            {
                Console.WriteLine($"Plaka: {plakalar[i]} - Müşteri: {musteriler[i]} - Tutar: {tutarlar[i]} TL");
                bulundu = true;
            }
        }

        if (!bulundu)
        {
            Console.WriteLine("Kayıt bulunamadı");
        }
    
    }
}
