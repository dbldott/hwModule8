using System;
using ShippingAdapterFactory.Contracts;
namespace ShippingAdapterFactory.Internal
{
    public class ShippingInhouse : IShipping
    {
        public void Ship(string id) => Console.WriteLine($"[Inhouse] ship {id}");
        public string Status(string id) => $"[Inhouse] {id} -> Preparing";
        public double Fee(double weight, string zone) => 4.0 + weight * 1.1;
    }
}
