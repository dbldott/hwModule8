using System;
namespace ShippingAdapterFactory.External
{
    public class QuickShip
    {
        public int Start(int code) { Console.WriteLine($"[QuickShip] Start {code}"); return code + 500; }
        public string Track(int ticket) => $"[QuickShip] {ticket} -> OnRoute";
        public double Calc(double weight) => 8.0 + weight * 0.95;
    }
}
