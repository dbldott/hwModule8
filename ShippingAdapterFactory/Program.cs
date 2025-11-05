using System;
using ShippingAdapterFactory.Contracts;
using ShippingAdapterFactory.Factory;

namespace ShippingAdapterFactory
{
    public static class Program
    {
        public static void Main()
        {
            IShipping s1 = ShippingFactory.Create("inhouse");
            s1.Ship("450");
            Console.WriteLine(s1.Status("450"));
            Console.WriteLine("Fee: " + s1.Fee(3.3, "KZ"));

            IShipping s2 = ShippingFactory.Create("quick");
            s2.Ship("902");
            Console.WriteLine(s2.Status("902"));
            Console.WriteLine("Fee: " + s2.Fee(1.5, "EU"));

            IShipping s3 = ShippingFactory.Create("euro");
            s3.Ship("ORD-77");
            Console.WriteLine(s3.Status("ORD-77"));
            Console.WriteLine("Fee: " + s3.Fee(2.2, "EU"));
        }
    }
}
