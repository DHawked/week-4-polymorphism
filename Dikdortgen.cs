using System;

namespace Polymorphism
{
    public class Dikdortgen : BaseGeometrikSekil
    {
        public Dikdortgen(double genislik, double yukseklik) : base(genislik, yukseklik)
        {
        }

        public override void BilgileriYazdir()
        {
            Console.WriteLine($"Dikdörtgen - Genişlik: {Genislik}, Yükseklik: {Yukseklik}");
        }
    }
}
