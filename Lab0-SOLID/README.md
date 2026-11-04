# Laboratory Work #0 - SOLID

A simple C# console application for a car rental system. It demonstrates two SOLID principles:
the **Liskov Substitution Principle (L)** and the **Dependency Inversion Principle (D)**.

## Project structure

```
CarRentalCli/
├── Program.cs                       Composition root (wires concrete classes together)
├── Models/
│   ├── Vehicle.cs                   Abstract base class
│   ├── Car.cs                       Uses default pricing
│   └── Truck.cs                     Adds an insurance fee to pricing
├── Abstractions/
│   ├── IVehicleRepository.cs        Storage abstraction
│   └── IReceiptWriter.cs            Output abstraction
├── Data/
│   └── InMemoryVehicleRepository.cs Concrete storage (in memory)
├── Services/
│   └── RentalService.cs             Business logic
├── Output/
│   └── ConsoleReceiptWriter.cs      Concrete output (console)
└── UI/
    └── ConsoleMenu.cs               User interaction
```

## Liskov Substitution Principle (L)

Subclasses of `Vehicle` can be used anywhere a `Vehicle` is expected. `RentalService` never checks
whether a vehicle is a `Car` or a `Truck`. It calls `CalculateRentalCost` and trusts the result.

- `Vehicle.CalculateRentalCost` defines the contract: it throws for fewer than one day and otherwise returns a positive amount.
- `Truck` overrides the method but keeps the same contract. It calls the base method first and then adds its fee, so it never accepts input the base class would reject and never returns a negative value.

A violation would look like a `Truck` that throws `NotSupportedException` for rentals under a week. `RentalService` would then break for a valid `Vehicle`.

## Dependency Inversion Principle (D)

High-level code does not depend on low-level details.

- `RentalService` depends on `IVehicleRepository` and `IReceiptWriter`, not on `InMemoryVehicleRepository` or `ConsoleReceiptWriter`.
- `Program.cs` is the only place that creates concrete objects and passes them in (constructor injection).

To change storage, write a new class that implements `IVehicleRepository` and change one line in `Program.cs`.

## Running

Open `Lab0-SOLID/CarRentalCli/CarRentalCli.csproj` in JetBrains Rider and press Run,
or from a terminal inside the `CarRentalCli` folder:

```
dotnet run
```

## Planned extensions for future labs

- File or database storage (a new `IVehicleRepository` implementation)
- A pricing policy interface (seasonal discounts, loyalty rates)
- Customer and rental history
