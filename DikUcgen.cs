using System;

namespace Polymorphism
{
    public class DikUcgen : BaseGeometrikSekil
    {
        public DikUcgen(double genislik, double yukseklik) : base(genislik, yukseklik)
        {
        }

        // Override AlanHesapla method for triangle (area = (width * height) / 2)
        public override double AlanHesapla()
        {
            return (Genislik * Yukseklik) / 2;
        }

        public override void BilgileriYazdir()
        {
            Console.WriteLine($"Dik Üçgen - Genişlik: {Genislik}, Yükseklik: {Yukseklik}");
        }
    }
}
