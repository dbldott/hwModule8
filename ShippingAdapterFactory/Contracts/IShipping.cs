namespace ShippingAdapterFactory.Contracts
{
    public interface IShipping
    {
        void Ship(string id);
        string Status(string id);
        double Fee(double weight, string zone);
    }
}
