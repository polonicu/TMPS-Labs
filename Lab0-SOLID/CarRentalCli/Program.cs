using CarRentalCli.Abstractions;
using CarRentalCli.Data;
using CarRentalCli.Output;
using CarRentalCli.Services;
using CarRentalCli.UI;

// Composition root: the only place where concrete classes are chosen.
// Everything else depends on abstractions (Dependency Inversion).
IVehicleRepository repository = new InMemoryVehicleRepository();
IReceiptWriter receiptWriter = new ConsoleReceiptWriter();

var rentalService = new RentalService(repository, receiptWriter);
var menu = new ConsoleMenu(rentalService);

menu.Run();
