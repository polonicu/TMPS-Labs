# Laboratory Work #3 - Structural Design Patterns: Report

## 1. Domain description

A console car rental application. A customer browses the available vehicles (cars and trucks), rents one for a number of days and may add extras (GPS, child seat, full insurance). The application prints a receipt and keeps a CSV ledger of finished rentals. A clerk can take a vehicle back; customers cannot. The project continues Lab #1: Factory Method creates the fleet, the Builder creates the receipt and the Singleton holds the company settings.

Patterns used: **Decorator**, **Proxy**, **Adapter**. One rent call passes through all three (see the end of section 2).

Folder structure:

```
CarRentalCli/
  Abstractions/   IRentalService, IRentalLog, IReceiptWriter, IVehicleRepository
  Models/         Vehicle, Car, Truck
  Factories/      VehicleFactory, CarFactory, TruckFactory      (Lab 1)
  Config/         CompanyConfig                                 (Lab 1)
  Output/         Receipt, ReceiptBuilder, ConsoleReceiptWriter (Lab 1)
  Pricing/        Decorator pattern
  Security/       Proxy pattern
  Logging/        Adapter pattern
  Services/       RentalService
  UI/, Demo/      client code
CarRentalCli.Tests/
```

## 2. Patterns

### 2.1 Decorator

**Problem it solves here.** A rental can have any mix of extras. Without a decorator we would need a subclass per combination (`CarWithGps`, `CarWithGpsAndSeat`, ...). With it, each extra is one small class and extras are stacked at runtime.

**Class diagram**

```mermaid
classDiagram
    class IPriceQuote {
        <<interface>>
        +int Days
        +decimal Total
        +IReadOnlyList~string~ Lines
    }
    class BaseQuote {
        -Vehicle _vehicle
        +BaseQuote(Vehicle, int days)
    }
    class QuoteDecorator {
        <<abstract>>
        -IPriceQuote _inner
        #decimal ExtraCost*
        +decimal Total
        +IReadOnlyList~string~ Lines
    }
    class GpsDecorator { #decimal ExtraCost }
    class ChildSeatDecorator { #decimal ExtraCost }
    class FullInsuranceDecorator { #decimal ExtraCost }
    class ExtrasCatalog {
        +Quote(Vehicle, int days, codes) IPriceQuote
        +Available
    }
    class RentalService
    IPriceQuote <|.. BaseQuote : Concrete Component
    IPriceQuote <|.. QuoteDecorator : Base Decorator
    QuoteDecorator o-- IPriceQuote : wraps
    QuoteDecorator <|-- GpsDecorator
    QuoteDecorator <|-- ChildSeatDecorator
    QuoteDecorator <|-- FullInsuranceDecorator
    ExtrasCatalog ..> QuoteDecorator : creates by [QuoteExtra] attribute
    RentalService --> ExtrasCatalog
    RentalService ..> IPriceQuote : uses
```

**Code** - [`Pricing/QuoteDecorator.cs`](CarRentalCli/Pricing/QuoteDecorator.cs) and [`Pricing/GpsDecorator.cs`](CarRentalCli/Pricing/GpsDecorator.cs)

```csharp
public abstract class QuoteDecorator : IPriceQuote
{
    private readonly IPriceQuote _inner;

    protected QuoteDecorator(IPriceQuote inner)
    {
        _inner = inner;
    }

    public int Days => _inner.Days;

    protected abstract decimal ExtraCost { get; }

    public decimal Total => _inner.Total + ExtraCost;

    public IReadOnlyList<string> Lines =>
        [.. _inner.Lines, $"{GetType().GetCustomAttribute<QuoteExtraAttribute>()!.Label}: +{ExtraCost:F2}"];
}

[QuoteExtra("gps", "GPS navigator")]
public class GpsDecorator : QuoteDecorator
{
    public GpsDecorator(IPriceQuote inner) : base(inner) { }

    protected override decimal ExtraCost => 4m * Days;
}
```

The decorator implements the same `IPriceQuote` as the thing it wraps and calls the wrapped quote before adding its own cost, so decorators can be nested in any depth and the client never knows how many layers there are. `ExtrasCatalog` finds every class marked with `[QuoteExtra]` by itself, so a new extra is one new class and no existing file changes.

**Unit tests** ([`Pricing/DecoratorTests.cs`](CarRentalCli.Tests/Pricing/DecoratorTests.cs))

| Test | What it checks |
|---|---|
| `Each_decorator_adds_its_own_cost_to_the_wrapped_quote` | 3 days of a 40/day car is 120; with GPS it is 132 |
| `Decorators_can_be_stacked_in_any_order_with_the_same_total` | Insurance+Seat+GPS and GPS+Insurance+Seat give the same total (171) |
| `Lines_list_the_base_price_and_every_extra_in_wrapping_order` | Receipt lines: base price first, then each extra |
| `Catalog_finds_every_marked_decorator_without_being_edited` | `gps`, `seat`, `ins` are discovered from the attribute |
| `Catalog_builds_the_stack_from_codes_and_rejects_unknown_codes` | Codes build the stack; an unknown code throws `ArgumentException` |

### 2.2 Proxy

**Problem it solves here.** Taking a vehicle back must be restricted to clerks. Putting role checks inside `RentalService` would mix business rules with security. The protection proxy has the same interface, checks the role and delegates, so `RentalService` stays unchanged.

**Class diagram**

```mermaid
classDiagram
    class IRentalService {
        <<interface>>
        +GetAvailableVehicles() IReadOnlyList~Vehicle~
        +Rent(string id, int days, extras) decimal
        +Return(string id)
    }
    class RentalService
    class AuthorizingRentalProxy {
        -IRentalService _inner
        -ICurrentUser _user
        -Require(Role needed, string action)
    }
    class ICurrentUser {
        <<interface>>
        +string Name
        +Role Role
    }
    class Session {
        +SignInAs(string name, Role role)
    }
    class ConsoleMenu
    IRentalService <|.. RentalService : Real Subject
    IRentalService <|.. AuthorizingRentalProxy : Proxy
    AuthorizingRentalProxy o-- IRentalService : delegates to
    AuthorizingRentalProxy --> ICurrentUser
    ICurrentUser <|.. Session
    ConsoleMenu --> IRentalService : Client
```

**Code** - [`Security/AuthorizingRentalProxy.cs`](CarRentalCli/Security/AuthorizingRentalProxy.cs)

```csharp
public decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null) =>
    _inner.Rent(vehicleId, days, extras);

public void Return(string vehicleId)
{
    Require(Role.Clerk, "return a vehicle");
    _inner.Return(vehicleId);
}

private void Require(Role needed, string action)
{
    if (_user.Role != needed)
        throw new UnauthorizedAccessException($"{_user.Name} ({_user.Role}) is not allowed to {action}. Needs role {needed}.");
}
```

The check runs before the delegate call, so a forbidden call never reaches the real service, and an allowed call is passed through with the same arguments and result. The menu holds an `IRentalService`, so it works the same with or without the proxy.

**Unit tests** ([`Security/ProxyTests.cs`](CarRentalCli.Tests/Security/ProxyTests.cs), with a hand-written spy as the stub)

| Test | What it checks |
|---|---|
| `Customer_cannot_return_a_vehicle_and_the_real_service_is_never_called` | Throws `UnauthorizedAccessException`; the spy recorded no call |
| `Clerk_can_return_and_the_call_reaches_the_real_service_unchanged` | The spy received exactly `return C1` |
| `Customer_can_rent_and_gets_the_real_result_back` | Rent passes through and returns the spy's value |
| `Proxy_follows_a_role_change_made_while_running` | Same proxy blocks, then allows after `SignInAs(clerk)` |

### 2.3 Adapter

**Problem it solves here.** We want to keep a ledger of rentals through our own `IRentalLog.Record(vehicle, days, total)`. The CSV library we chose, **CsvHelper** (third-party NuGet package, code we did not write and cannot change), has a different API: `WriteHeader`, `WriteRecord`, `NextRecord`, `Flush`. The adapter bridges the two.

**Class diagram**

```mermaid
classDiagram
    class IRentalLog {
        <<interface>>
        +Record(Vehicle, int days, decimal total)
    }
    class CsvRentalLogAdapter {
        -CsvWriter _writer
        +CsvRentalLogAdapter(CsvWriter)
        +Record(Vehicle, int days, decimal total)
    }
    class CsvWriter {
        <<CsvHelper, Adaptee>>
        +WriteHeader~T~()
        +WriteRecord~T~(T record)
        +NextRecord()
        +Flush()
    }
    class LogRow {
        +string Date
        +string VehicleId
        +string Category
        +int Days
        +decimal Total
    }
    class RentalService
    IRentalLog <|.. CsvRentalLogAdapter : Adapter
    CsvRentalLogAdapter o-- CsvWriter : adapts
    CsvRentalLogAdapter ..> LogRow : builds
    RentalService --> IRentalLog : Client
```

**Code** - [`Logging/CsvRentalLogAdapter.cs`](CarRentalCli/Logging/CsvRentalLogAdapter.cs)

```csharp
public class CsvRentalLogAdapter : IRentalLog
{
    private readonly CsvWriter _writer;

    public CsvRentalLogAdapter(CsvWriter writer)
    {
        _writer = writer;
        _writer.WriteHeader<LogRow>();
        _writer.NextRecord();
    }

    public void Record(Vehicle vehicle, int days, decimal total)
    {
        _writer.WriteRecord(new LogRow
        {
            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            VehicleId = vehicle.Id,
            Category = vehicle.Category,
            Days = days,
            Total = total
        });
        _writer.NextRecord();
        _writer.Flush();
    }
}
```

`Record` translates our three arguments into the `LogRow` and the four-step call sequence the library expects. `RentalService` only knows `IRentalLog`; replacing CsvHelper with a database or JSON log means a new adapter and no change to the service.

**Unit tests** ([`Logging/AdapterTests.cs`](CarRentalCli.Tests/Logging/AdapterTests.cs), the real `CsvWriter` writes to a `StringWriter`)

| Test | What it checks |
|---|---|
| `Adapter_writes_the_header_when_it_is_created` | First line is `Date,VehicleId,Category,Days,Total` |
| `Record_translates_our_call_into_one_csv_row` | A truck rental becomes a row ending `,T1,Truck,2,205` |
| `Every_record_adds_exactly_one_row` | Two records give header plus two rows |

### 2.4 How the patterns interact

One `Rent` call from the menu passes through all three patterns:

`ConsoleMenu` -> **Proxy** (`AuthorizingRentalProxy`) -> `RentalService` -> **Decorators** (`ExtrasCatalog` builds the stack) -> Builder receipt -> **Adapter** (`CsvRentalLogAdapter`) -> `rentals.csv`

Everything is wired in `Program.cs`; every arrow except the first points at an interface. The path is checked by [`InteractionTests.cs`](CarRentalCli.Tests/InteractionTests.cs):

| Test | What it checks |
|---|---|
| `One_rent_call_goes_through_proxy_decorators_receipt_and_csv_adapter` | Rent with insurance on a truck: total 221 in the return value, the receipt quote and the CSV row |
| `A_blocked_return_changes_nothing_and_a_clerk_can_then_return` | Customer return is blocked and the truck stays rented; after switching to clerk it is returned |

Output of `dotnet run -- --demo`:

```
1. DECORATOR: stack extras on a price, in any order
---------------------------------------------------
  Ford Transit x 3 day(s): 295.00
  GPS navigator: +12.00
  Child seat: +15.00
  gps+seat total = 322.00, seat+gps total = 322.00

2. PROXY: the role decides what reaches the real service
--------------------------------------------------------
  customer returns T1: BLOCKED - guest (Customer) is not allowed to return a vehicle. Needs role Clerk.
  now signed in as clerk (Clerk)

3. ALL TOGETHER: Proxy -> RentalService -> Decorators -> Receipt builder -> Adapter -> CSV
------------------------------------------------------------------------------------------

------------------------------------------
  TMPS CAR RENTAL - RECEIPT
------------------------------------------
  Vehicle:  Ford Transit (T1)
  Type:     Truck
  Days:     2
    - Ford Transit x 2 day(s): 205.00
    - Full insurance: +16.00
    - GPS navigator: +8.00
  Total:    229.00 MDL
------------------------------------------
  Rent returned total 229.00
  T1 returned by the clerk (proxy allowed it)

4. ADAPTER result: rentals.csv
------------------------------
Date,VehicleId,Category,Days,Total
2026-12-04 15:41,T1,Truck,2,229
```

### 2.5 Requirements checklist

| Requirement | How it is met |
|---|---|
| Three patterns with full structure | Decorator (component, concrete component, base decorator, 3 concrete decorators), Proxy (subject, real subject, proxy), Adapter (target, adapter, adaptee) |
| Patterns interact | Section 2.4 |
| Client depends on abstractions | `ConsoleMenu` -> `IRentalService`; `RentalService` -> `IPriceQuote`, `IRentalLog`, `IReceiptWriter`, `IVehicleRepository` |
| Open for extension | New extra: one class with `[QuoteExtra]`. New log target: one new `IRentalLog`. New role rule: a new proxy. |
| Builds on Lab 1 | Factory Method creates the fleet; Builder creates the receipt (now fed by the quote); Singleton for company settings |
| Adapter on code we cannot change | CsvHelper 33.1.0 from NuGet |
| Unit tests, 2+ per pattern, one command | 14 tests, `dotnet test` |

## 3. Unit test run

```
Passed CarRentalCli.Tests.Pricing.DecoratorTests.Decorators_can_be_stacked_in_any_order_with_the_same_total
Passed CarRentalCli.Tests.Pricing.DecoratorTests.Lines_list_the_base_price_and_every_extra_in_wrapping_order
Passed CarRentalCli.Tests.Pricing.DecoratorTests.Catalog_builds_the_stack_from_codes_and_rejects_unknown_codes
Passed CarRentalCli.Tests.Pricing.DecoratorTests.Catalog_finds_every_marked_decorator_without_being_edited
Passed CarRentalCli.Tests.Pricing.DecoratorTests.Each_decorator_adds_its_own_cost_to_the_wrapped_quote
Passed CarRentalCli.Tests.Security.ProxyTests.Customer_can_rent_and_gets_the_real_result_back
Passed CarRentalCli.Tests.Security.ProxyTests.Proxy_follows_a_role_change_made_while_running
Passed CarRentalCli.Tests.Security.ProxyTests.Customer_cannot_return_a_vehicle_and_the_real_service_is_never_called
Passed CarRentalCli.Tests.Security.ProxyTests.Clerk_can_return_and_the_call_reaches_the_real_service_unchanged
Passed CarRentalCli.Tests.Logging.AdapterTests.Every_record_adds_exactly_one_row
Passed CarRentalCli.Tests.Logging.AdapterTests.Adapter_writes_the_header_when_it_is_created
Passed CarRentalCli.Tests.Logging.AdapterTests.Record_translates_our_call_into_one_csv_row
Passed CarRentalCli.Tests.InteractionTests.One_rent_call_goes_through_proxy_decorators_receipt_and_csv_adapter
Passed CarRentalCli.Tests.InteractionTests.A_blocked_return_changes_nothing_and_a_clerk_can_then_return

Test Run Successful.
Total tests: 14
Passed: 14
```

## 4. Conclusions

- **Harder than expected:** Finding a real adaptee. Adapting a class we wrote would not count, so a third-party library was needed, and CsvHelper 34 turned out to be a rewrite with a different API, so the project pins 33.1.0. Making "new extra = new class only" also took some thought: the `[QuoteExtra]` attribute plus a scan in `ExtrasCatalog` replaced a list that someone would have to edit.
- **Design differently:** The extras are all additive, so the order never changes the price. A percentage discount decorator would make the order matter, and the "any order" test would then need a different expectation. The proxy has one hard-coded rule (`Return` needs a clerk); a table of permissions per method would scale better. `RentalService` now takes four collaborators; a Facade (not implemented) could group the receipt and the log if more outputs are added.
- **Known limits:** `rentals.csv` is overwritten on every run, so the header is never duplicated. The role switch in the menu has no password; it exists to demonstrate the proxy.
