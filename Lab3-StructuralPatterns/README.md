# Laboratory Work #3 - Structural Design Patterns

The car rental console application from Labs #0 and #1, extended with three structural patterns that work together.

## Patterns implemented

| Pattern | Where | What it does here |
|---|---|---|
| Decorator | `CarRentalCli/Patterns/Decorator.cs`, `ExtrasCatalog.cs` | Rental extras (GPS, child seat, full insurance) wrap a price quote and add to it. Any combination can be stacked at runtime. |
| Proxy | `CarRentalCli/Patterns/Proxy.cs` | Stands in for `RentalService`, checks the user's role, then delegates. Only clerks can take a vehicle back. |
| Adapter | `CarRentalCli/Patterns/Adapter.cs` | Adapts the third-party `CsvHelper.CsvWriter` to our `IRentalLog` interface and writes a CSV ledger. |

Patterns from Lab #1 that are reused: Factory Method (builds the fleet), Builder (builds the receipt, now with the quote lines), Singleton (company settings).

Path through all patterns: `ConsoleMenu -> AuthorizingRentalProxy -> RentalService -> ExtrasCatalog/Decorators -> ReceiptBuilder -> CsvRentalLogAdapter`.

## Patterns not implemented (for reference)

- **Facade:** One simple class in front of a complex subsystem. A `RentalDesk` could hide the repository, pricing, receipts and log behind `Rent()`. Here `RentalService` already plays that role, so a facade would only add a layer.
- **Bridge:** Splits an abstraction from its implementation so both vary alone, for example `Vehicle` types (car, truck) times `Pricing` implementations. It pays off when both sides really have several variants.
- **Composite:** Treats one object and a group the same way, for example a `FleetGroup` of vehicles with a total price. Fits tree structures.
- **Flyweight:** Shares common state between many small objects, for example one shared `VehicleModelInfo` for thousands of cars of the same model. Needed only when memory is a problem.

## Running

Interactive menu:

```
cd CarRentalCli
dotnet run
```

Scripted demo of every pattern (no input needed):

```
cd CarRentalCli
dotnet run -- --demo
```

Both write `rentals.csv` in the current folder (a new file on every run).

## Tests

One command from this folder:

```
dotnet test
```

CsvHelper is pinned to 33.1.0. Version 34 is a rewrite with a different API.
