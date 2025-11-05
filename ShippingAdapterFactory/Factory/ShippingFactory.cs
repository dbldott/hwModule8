using ShippingAdapterFactory.Contracts;
using ShippingAdapterFactory.Internal;
using ShippingAdapterFactory.Adapters;
using ShippingAdapterFactory.External;

namespace ShippingAdapterFactory.Factory
{
    public static class ShippingFactory
    {
        public static IShipping Create(string provider) => provider switch
        {
            "inhouse" => new ShippingInhouse(),
            "quick"   => new QuickShipAdapter(new QuickShip()),
            "euro"    => new EuroPostAdapter(new EuroPost()),
            "global"  => new GlobalCourierAdapter(new GlobalCourier()),
            _         => new ShippingInhouse()
        };
    }
}
