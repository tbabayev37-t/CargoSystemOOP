public class ExpressShippingService : IShippingService
{
    public double CalculatePrice(double weight)
    {
        return (weight * 10) + 30;
    }
}