public class LocalShippingService : IShippingService
{
    public decimal CalculateShippingPrice(Cargo cargo)
    {
        return (decimal)cargo.Weight * 2;
    }
}
