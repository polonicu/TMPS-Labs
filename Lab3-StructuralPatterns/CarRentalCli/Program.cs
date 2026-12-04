using CarRentalCli.Abstractions;
using CarRentalCli.Config;
using CarRentalCli.Data;
using CarRentalCli.Factories;
using CarRentalCli.Models;
using CarRentalCli.Output;
using CarRentalCli.Pricing;
using CarRentalCli.Services;
using CarRentalCli.UI;

// FACTORY METHOD: each factory decides how its vehicles are created.
VehicleFactory carFactory = new CarFactory();
VehicleFactory transitFactory = new TruckFactory(insuranceFee: 25m);
VehicleFactory sprinterFactory = new TruckFactory(insuranceFee: 30m);

List<Vehicle> fleet =
[
    carFactory.CreateVehicle("C1", "Toyota", "Corolla", 40m),
    carFactory.CreateVehicle("C2", "Skoda", "Octavia", 50m),
    carFactory.CreateVehicle("C3", "Renault", "Clio", 35m),
    transitFactory.CreateVehicle("T1", "Ford", "Transit", 90m),
    sprinterFactory.CreateVehicle("T2", "Mercedes", "Sprinter", 110m)
];

// DEPENDENCY INJECTION: concrete classes are created here and passed in.
IVehicleRepository repository = new InMemoryVehicleRepository(fleet);
IReceiptWriter receiptWriter = new ConsoleReceiptWriter();
var extras = new ExtrasCatalog();
var rentalService = new RentalService(repository, receiptWriter, extras);
var menu = new ConsoleMenu(rentalService, extras);

// SINGLETON: the same shared configuration object is used across the app.
Console.WriteLine($"Welcome to {CompanyConfig.Instance.Name}, {CompanyConfig.Instance.Address}");

menu.Run();
