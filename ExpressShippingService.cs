public class ExpressShippingService : IShippingService
{
    public decimal CalculateShippingPrice(Cargo cargo)
    {
        return (decimal)cargo.Weight * 5;
    }
}