using System;

namespace Polymorphism
{
    public abstract class BaseGeometrikSekil
    {
        public double Genislik { get; set; }
        public double Yukseklik { get; set; }

        public BaseGeometrikSekil(double genislik, double yukseklik)
        {
            Genislik = genislik;
            Yukseklik = yukseklik;
        }

        // Virtual method that can be overridden by derived classes
        public virtual double AlanHesapla()
        {
            return Genislik * Yukseklik;
        }

        public virtual void BilgileriYazdir()
        {
            Console.WriteLine($"Genişlik: {Genislik}, Yükseklik: {Yukseklik}");
        }
    }
}
