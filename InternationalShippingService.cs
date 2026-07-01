public class InternationalShippingService : IShippingService
{
    public decimal CalculateShippingPrice(Cargo cargo)
    {
        return (decimal)cargo.Weight * 12;
    }
}
