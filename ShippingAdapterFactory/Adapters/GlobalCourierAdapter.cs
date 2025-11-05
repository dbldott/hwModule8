using System;
using ShippingAdapterFactory.Contracts;
using ShippingAdapterFactory.External;

namespace ShippingAdapterFactory.Adapters
{
    public class GlobalCourierAdapter : IShipping
    {
        private readonly GlobalCourier _g;
        public GlobalCourierAdapter(GlobalCourier g) => _g = g;
        public void Ship(string id) => _g.Make(id);
        public string Status(string id) => _g.Check(Guid.Empty);
        public double Fee(double weight, string zone) => _g.Price(9.5, weight);
    }
}
