public class InternationalShippingService : IShippingService
{
    public double CalculatePrice(double weight)
    {
        return (weight*5)+20;
    }
}
