using ShippingAdapterFactory.Contracts;
using ShippingAdapterFactory.External;

namespace ShippingAdapterFactory.Adapters
{
    public class EuroPostAdapter : IShipping
    {
        private readonly EuroPost _e;
        public EuroPostAdapter(EuroPost e) => _e = e;

        public void Ship(string id) => _e.Create(id);
        public string Status(string id) => _e.Query("EU-TRACK");
        public double Fee(double weight, string zone) => _e.Quote(zone, weight);
    }
}
