public class CargoManager
{
    private readonly List<Cargo> _cargos;
    public CargoManager()
    {
        _cargos = new List<Cargo>();
    }
    public void AddCargo(Cargo cargo, IShippingService shippingService)
    {
        decimal price = shippingService.CalculateShippingPrice(cargo);

        cargo.Price = price;

        _cargos.Add(cargo);

        Console.WriteLine($"[SİSTEM]: {cargo.ReceiverName} adına olan kargo sistemə elave olundu. Qiymet: {price} AZN");
    }

    public void DisplayAllCargos()
    {
        Console.WriteLine("\n====== BÜTÜN KARQOLARIN SİYAHISI ======");
        if (_cargos.Count == 0)
        {
            Console.WriteLine("Sistemde hele ki, heç bir kargo yoxdur.");
            return;
        }

        foreach (var cargo in _cargos)
        {
            Console.WriteLine($"ID: {cargo.Id} | Alıcı: {cargo.ReceiverName} | Çeki: {cargo.Weight} kq | Qiymet: {cargo.Price} AZN");
        }
        Console.WriteLine("=======================================\n");
    }
}