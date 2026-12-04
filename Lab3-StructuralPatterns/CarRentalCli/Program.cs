using CarRentalCli.Abstractions;
using CarRentalCli.Config;
using CarRentalCli.Data;
using CarRentalCli.Demo;
using CarRentalCli.Factories;
using System.Globalization;
using CarRentalCli.Logging;
using CsvHelper;
using CarRentalCli.Models;
using CarRentalCli.Output;
using CarRentalCli.Pricing;
using CarRentalCli.Security;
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
// ADAPTER: CsvHelper's CsvWriter is adapted to our IRentalLog. A new file is written on every run.
using var csvWriter = new CsvWriter(new StreamWriter("rentals.csv"), CultureInfo.InvariantCulture);
IRentalLog rentalLog = new CsvRentalLogAdapter(csvWriter);

var realService = new RentalService(repository, receiptWriter, extras, rentalLog);

// PROXY: the menu gets the proxy, which checks the role before the real service is reached.
var session = new Session("guest", Role.Customer);
IRentalService rentalService = new AuthorizingRentalProxy(realService, session);
if (args.Contains("--demo"))
{
    new StructuralDemo(rentalService, session, extras, fleet[3], "rentals.csv").Run();
    return;
}

var menu = new ConsoleMenu(rentalService, extras, session);

// SINGLETON: the same shared configuration object is used across the app.
Console.WriteLine($"Welcome to {CompanyConfig.Instance.Name}, {CompanyConfig.Instance.Address}");

menu.Run();
