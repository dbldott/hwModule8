using System;
namespace ShippingAdapterFactory.External
{
    public class GlobalCourier
    {
        public Guid Make(string id) { Console.WriteLine($"[GlobalCourier] Make {id}"); return Guid.NewGuid(); }
        public string Check(Guid g) => $"[GlobalCourier] {g} -> Pending";
        public double Price(double baseFee, double w) => baseFee + 0.7 * w;
    }
}
