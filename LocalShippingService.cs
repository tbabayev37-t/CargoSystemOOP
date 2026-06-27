public class LocalShippingService : IShippingService
{
    public double CalculatePrice(double weight)
    {
        return (weight*2)+5;
    }
}
