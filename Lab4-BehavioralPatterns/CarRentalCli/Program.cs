using CarRentalCli.Domain;
using CarRentalCli.Patterns;
using CarRentalCli.Client;
using System.Globalization;
using CsvHelper;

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
// OBSERVER: observers subscribe to every vehicle. Vehicle.Unsubscribe removes them again.
var audit = new AuditLogObserver(Console.Out);
var alert = new MaintenanceAlertObserver(Console.Out);
foreach (var vehicle in fleet)
{
    vehicle.Subscribe(audit);
    vehicle.Subscribe(alert);
}

// COMMAND: every user action goes through the invoker, which keeps the history for undo.
var invoker = new CommandInvoker();

if (args.Contains("--demo"))
{
    new StructuralDemo(rentalService, session, extras, fleet[3], "rentals.csv").Run();
    new BehavioralDemo(rentalService, session, invoker, fleet, audit).Run();
    return;
}

var menu = new ConsoleMenu(rentalService, extras, session, invoker);

// SINGLETON: the same shared configuration object is used across the app.
Console.WriteLine($"Welcome to {CompanyConfig.Instance.Name}, {CompanyConfig.Instance.Address}");

menu.Run();
