CargoManager cargoManager = new CargoManager();

IShippingService localService = new LocalShippingService();
IShippingService expressService = new ExpressShippingService();
IShippingService intService = new InternationalShippingService();

Console.WriteLine("--- UGURLU KARQO ELAVE EDİLMESİ ---");

try
{
    Cargo cargo1 = new Cargo(1, "Ali Aliyev", 5.5);  
    Cargo cargo2 = new Cargo(2, "Vali Valiyev", 2.0);    
    Cargo cargo3 = new Cargo(3, "Tuncay Babayev", 10.0);  

    cargoManager.AddCargo(cargo1, localService);  
    cargoManager.AddCargo(cargo2, expressService); 
    cargoManager.AddCargo(cargo3, intService);     
}
catch (Exception ex)
{
    Console.WriteLine($"[GÖZLENİLMEYEN XETA]: {ex.Message}");
}

Console.WriteLine("\n--- XETALI KARQO SINAGI (VALIDATION) ---");

try
{
    Console.WriteLine("Menfi çekili kargo yaradılmağa çalisilir...");
    Cargo faultyCargo = new Cargo(4, "Hasan Hasanov", -3.5);

    cargoManager.AddCargo(faultyCargo, localService);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"[XETA TUTULDU]: {ex.Message}");
}

cargoManager.DisplayAllCargos();

Console.ReadLine();