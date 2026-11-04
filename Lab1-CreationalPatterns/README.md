# Laboratory Work #1 - Creational Design Patterns

The same car rental console application as Lab #0, extended with three creational design patterns.

## Patterns implemented

### 1. Singleton
- **Where:** `Config/CompanyConfig.cs`
- **What:** Holds company settings (name, address, currency). Only one instance exists.
- **How:** The constructor is private, a static `Instance` property returns the object, and `Lazy<T>` makes creation thread-safe.
- **Used by:** `ReceiptBuilder` (receipt header and currency) and `Program.cs` (welcome message).

### 2. Builder
- **Where:** `Output/ReceiptBuilder.cs` and `Output/Receipt.cs`
- **What:** Builds a receipt step by step: `ForVehicle()`, `ForDays()`, `WithTotal()`, then `Build()`.
- **Why:** A receipt has several parts. The builder makes the steps readable, and `Build()` rejects incomplete receipts.
- **Used by:** `ConsoleReceiptWriter`.

### 3. Factory Method
- **Where:** `Factories/VehicleFactory.cs` (abstract creator), `CarFactory.cs` and `TruckFactory.cs` (concrete creators)
- **What:** `VehicleFactory` declares `CreateVehicle()`. Each subclass decides which `Vehicle` to create.
- **Used by:** `Program.cs` builds the fleet with the factories.

## Patterns not implemented (for reference)

- **Abstract Factory:** Would create a family of related objects, for example a car and its matching insurance policy, through one interface. It is a larger version of Factory Method.
- **Prototype:** Creates new objects by copying an existing one, for example cloning a standard rental template and changing only the ID. It is useful when creating objects is expensive.
- **Object Pooling:** Reuses a set of expensive objects instead of creating and destroying them. It would fit a pool of database connections, not a car rental.

## Running

Open `Lab1-CreationalPatterns/CarRentalCli/CarRentalCli.csproj` in Rider, or run `dotnet run` inside the `CarRentalCli` folder.
