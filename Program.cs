using System;

namespace Polymorphism
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Geometrik Şekiller Alan Hesaplama Uygulaması ===\n");

            // Polymorphism kullanarak farklı geometrik şekiller oluşturuyoruz
            BaseGeometrikSekil[] sekiller = new BaseGeometrikSekil[]
            {
                new Kare(5),                    // Kenar uzunluğu 5 olan kare
                new Dikdortgen(6, 4),           // Genişlik 6, yükseklik 4 olan dikdörtgen
                new DikUcgen(8, 3)              // Genişlik 8, yükseklik 3 olan dik üçgen
            };

            // Her şekil için bilgileri yazdır ve alan hesapla
            for (int i = 0; i < sekiller.Length; i++)
            {
                Console.WriteLine($"Şekil {i + 1}:");
                sekiller[i].BilgileriYazdir();
                Console.WriteLine($"Alan: {sekiller[i].AlanHesapla():F2} birim kare");
                Console.WriteLine("----------------------------------------");
            }

            Console.WriteLine("\nPolymorphism Özeti:");
            Console.WriteLine("- Kare ve Dikdörtgen için alan = Genişlik × Yükseklik");
            Console.WriteLine("- Dik Üçgen için alan = (Genişlik × Yükseklik) ÷ 2");
            Console.WriteLine("- Aynı AlanHesapla() metodu farklı şekillerde farklı sonuçlar veriyor!");

            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
