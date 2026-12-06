# Laboratory Work #4 - Behavioral Design Patterns

The car rental console application from Labs #0, #1 and #3, extended with three behavioral patterns that work together.

## Patterns implemented

| Pattern | Where | What it does here |
|---|---|---|
| State | `CarRentalCli/Patterns/State.cs` | A vehicle is Available, Rented or in Maintenance. Each state class decides which actions are allowed and what the next state is. |
| Observer | `CarRentalCli/Patterns/Observer.cs` | A vehicle announces every state change. An audit log and a maintenance alert subscribe and unsubscribe while the program runs. |
| Command | `CarRentalCli/Patterns/Command.cs` | Rent, return, send to maintenance and finish maintenance are command objects with `Execute()` and `Undo()`. An invoker keeps the history. |

Everything from Lab #3 is kept: Decorator (rental extras), Proxy (role check), Adapter (CSV ledger), plus Factory Method, Builder and Singleton from Lab #1.

Path through the patterns: `ConsoleMenu -> CommandInvoker -> RentCommand -> AuthorizingRentalProxy -> RentalService -> Vehicle (State change) -> Observers`.

Behavior that changes at runtime: vehicle states (menu options 2, 3, 4, 5), user role (option 8), and undo (option 6). Observers can be subscribed and unsubscribed at runtime (see the demo).

## Patterns not implemented (for reference)

- **Chain of Responsibility:** A request passes along handlers until one handles it, for example approval of a long rental by clerk, then manager, then owner.
- **Interpreter (good to know):** Defines a small grammar and evaluates sentences, for example a rental rule like `days > 7 and category = Truck`.
- **Iterator:** Walks a collection without exposing how it is stored, for example a custom traversal of the fleet by category.
- **Mediator:** Objects talk through one central object instead of to each other, for example a dispatcher between vehicles, clerks and customers.
- **Memento:** Saves and restores an object's state without exposing it, for example a snapshot of the whole fleet. Undo here is done with commands instead.
- **Strategy:** Interchangeable algorithms chosen at runtime, for example standard, weekend and loyalty pricing.
- **Template Method:** The base class fixes the order of an algorithm and subclasses fill in steps, for example one receipt layout with different header and footer steps.
- **Visitor:** Adds an operation to a class hierarchy through `accept/visit` double dispatch, for example a yearly maintenance cost report over cars and trucks.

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
