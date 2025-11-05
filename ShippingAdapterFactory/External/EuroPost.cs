using System;
namespace ShippingAdapterFactory.External
{
    public class EuroPost
    {
        public string Create(string order) { Console.WriteLine($"[EuroPost] Create {order}"); return "EU-TRACK"; }
        public string Query(string t) => $"[EuroPost] {t} -> Delivered";
        public double Quote(string zone, double w) => zone == "EU" ? 14 + w * 0.8 : 16 + w;
    }
}
