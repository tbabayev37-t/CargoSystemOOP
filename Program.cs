IShippingService localCarrier = new LocalShippingService();
CargoManager manager1 = new CargoManager(localCarrier);
manager1.ShipOrder(4.5);

IShippingService internationalCarrier = new InternationalShippingService();
CargoManager manager2 = new CargoManager(internationalCarrier);
manager2.ShipOrder(4.5);

IShippingService expressCarrier = new ExpressShippingService();
CargoManager manager3 = new CargoManager(expressCarrier);
manager3.ShipOrder(4.5);