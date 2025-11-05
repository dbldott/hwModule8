using ShippingAdapterFactory.Contracts;
using ShippingAdapterFactory.External;

namespace ShippingAdapterFactory.Adapters
{
    public class QuickShipAdapter : IShipping
    {
        private readonly QuickShip _q;
        public QuickShipAdapter(QuickShip q) => _q = q;

        public void Ship(string id) => _q.Start(int.TryParse(id, out var code) ? code : 0);
        public string Status(string id) => _q.Track(int.TryParse(id, out var code) ? code + 500 : 500);
        public double Fee(double weight, string zone) => _q.Calc(weight);
    }
}
