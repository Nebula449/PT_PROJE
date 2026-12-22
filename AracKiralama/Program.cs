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
        Console.Write("Plaka giriniz: ");
        string plaka = Console.ReadLine();

        Console.Write("Müşteri adını giriniz: ");
        string musteri = Console.ReadLine();

        Console.WriteLine(musteri + " - " + plaka);
    }

    static void AracListele()
    {
        Console.WriteLine("Yapılacak");   
    }

    static void Ara()
    {
        Console.WriteLine("Yapılacak");   
    }
}