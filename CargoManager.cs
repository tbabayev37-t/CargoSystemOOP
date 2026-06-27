public class CargoManager
{
    private readonly IShippingService _shippingService;
    public CargoManager(IShippingService shippingService)
    {
        _shippingService = shippingService;
    }
    public void ShipOrder(double weight)
    {
        double finalPrice = _shippingService.CalculatePrice(weight);
        Console.WriteLine(" ----- Karqo Sistemi -----");
        Console.WriteLine($"Mehsulun cekisi: {weight}");
        Console.WriteLine($"Yekun catdirilma qiymeti: {finalPrice}");
        Console.WriteLine(" -------------------------");
    }
}