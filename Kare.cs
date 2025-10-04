using System;

namespace Polymorphism
{
    public class Kare : BaseGeometrikSekil
    {
        public Kare(double kenar) : base(kenar, kenar)
        {
        }

        public override void BilgileriYazdir()
        {
            Console.WriteLine($"Kare - Kenar: {Genislik}");
        }
    }
}
