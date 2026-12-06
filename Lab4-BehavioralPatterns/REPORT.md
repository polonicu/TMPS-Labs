# Laboratory Work #4 - Behavioral Design Patterns: Report

## 1. Domain description

A console car rental application. Vehicles (cars and trucks) can be rented with extras, returned, and sent to maintenance. Every vehicle has a lifecycle (available, rented, in maintenance), every user action can be undone, and two observers (audit log, maintenance alert) follow what happens to the fleet. It continues Labs #1 and #3 and keeps all of Lab #3: Factory Method creates the fleet, the Builder creates receipts, Decorators price the extras, a Proxy checks the user's role and an Adapter writes a CSV ledger.

Patterns used in this lab: **State**, **Observer**, **Command**. One user action passes through all three (section 2.4).

Folder structure (all Lab #3 files are kept; only the Proxy and its tests grew, to cover the new service methods):

```
CarRentalCli/
  Domain/     the Lab 1 application: Vehicles (Vehicle, Car, Truck), VehicleFactories (Factory Method),
              Receipts (Builder), CompanyConfig (Singleton), Interfaces, InMemoryVehicleRepository, RentalService
  Patterns/   Decorator.cs, ExtrasCatalog.cs, Proxy.cs, Adapter.cs   <- Lab 3, kept
              State.cs, Observer.cs, Command.cs                       <- the three patterns of this lab
  Client/     ConsoleMenu, Demo (StructuralDemo from Lab 3 and BehavioralDemo)
  Program.cs
CarRentalCli.Tests/   Lab 3: DecoratorTests, ProxyTests, AdapterTests, InteractionTests
                      Lab 4: StateTests, ObserverTests, CommandTests, InteractionBehavioralTests
```

## 2. Patterns

### 2.1 State

**Problem it solves here.** A vehicle may be rented only when it is available, returned only when it is rented, and sent to maintenance only when it is available. With a `bool IsAvailable` and `if` checks in the service, every new status (maintenance) would add more conditions in more places. With State, each status is a class that knows its own valid actions.

**Class diagram**

```mermaid
classDiagram
    class Vehicle {
        <<Context>>
        +IVehicleState State
        +bool IsAvailable
        +Rent()
        +Return()
        +SendToMaintenance()
        +FinishMaintenance()
        ~TransitionTo(IVehicleState next)
    }
    class IVehicleState {
        <<interface>>
        +string Name
        +bool IsAvailable
        +Rent(Vehicle)
        +Return(Vehicle)
        +SendToMaintenance(Vehicle)
        +FinishMaintenance(Vehicle)
    }
    class VehicleState {
        <<abstract>>
        every action throws by default
    }
    class AvailableState
    class RentedState
    class MaintenanceState
    Vehicle o-- IVehicleState : current state
    IVehicleState <|.. VehicleState
    VehicleState <|-- AvailableState
    VehicleState <|-- RentedState
    VehicleState <|-- MaintenanceState
    AvailableState ..> RentedState : Rent
    AvailableState ..> MaintenanceState : SendToMaintenance
    RentedState ..> AvailableState : Return
    MaintenanceState ..> AvailableState : FinishMaintenance
```

Transitions: Available -> Rented (`Rent`), Rented -> Available (`Return`), Available -> Maintenance (`SendToMaintenance`), Maintenance -> Available (`FinishMaintenance`). Everything else is rejected.

**Code** - [`Domain/Vehicles.cs`](CarRentalCli/Domain/Vehicles.cs), [`Patterns/State.cs`](CarRentalCli/Patterns/State.cs)

```csharp
// Vehicle (context): forwards to the current state
public void Rent() => State.Rent(this);
public void Return() => State.Return(this);

internal void TransitionTo(IVehicleState next)
{
    string from = State.Name;
    State = next;
    Notify(from, next.Name);
}

// AvailableState: the only two valid actions, each names the next state
public override void Rent(Vehicle vehicle) => vehicle.TransitionTo(new RentedState());
public override void SendToMaintenance(Vehicle vehicle) => vehicle.TransitionTo(new MaintenanceState());

// VehicleState: everything not overridden is forbidden
public virtual void Rent(Vehicle vehicle) => Forbidden(vehicle, "be rented");
```

The context has no `if` or `switch` on the status: it delegates, and the state object picks the next state. Adding a status means adding one class; the transitions live next to the status that owns them, not in client code.

**Unit tests** ([`StateTests.cs`](CarRentalCli.Tests/StateTests.cs))

| Test | What it checks |
|---|---|
| `A_new_vehicle_starts_available` | Initial state is `AvailableState` and `IsAvailable` is true |
| `Valid_transitions_walk_through_all_three_states` | Rent, return, maintenance and back each land in the expected state |
| `A_rented_vehicle_cannot_be_rented_again_or_sent_to_maintenance` | Forbidden calls throw and the state stays `RentedState` |
| `A_vehicle_in_maintenance_cannot_be_rented_or_returned` | Forbidden calls throw, message names the state |
| `An_available_vehicle_cannot_be_returned_or_finish_maintenance` | Forbidden calls on `AvailableState` throw |

### 2.2 Observer

**Problem it solves here.** Several parts of the program care when a vehicle changes state (audit trail, statistics, alerts), and the vehicle must not know about any of them. Observers join and leave at runtime, so the audit can be switched off without touching `Vehicle`.

**Class diagram**

```mermaid
classDiagram
    class IVehicleSubject {
        <<interface>>
        +Subscribe(IVehicleObserver)
        +Unsubscribe(IVehicleObserver)
    }
    class Vehicle {
        <<Subject>>
        -List~IVehicleObserver~ _observers
        -Notify(string from, string to)
    }
    class IVehicleObserver {
        <<interface>>
        +OnStateChanged(Vehicle, string from, string to)
    }
    class AuditLogObserver
    class MaintenanceAlertObserver
    IVehicleSubject <|.. Vehicle
    Vehicle o-- IVehicleObserver : notifies
    IVehicleObserver <|.. AuditLogObserver
    IVehicleObserver <|.. MaintenanceAlertObserver
```

**Code** - [`Domain/Vehicles.cs`](CarRentalCli/Domain/Vehicles.cs)

```csharp
public void Subscribe(IVehicleObserver observer)
{
    if (!_observers.Contains(observer))
        _observers.Add(observer);
}

public void Unsubscribe(IVehicleObserver observer) => _observers.Remove(observer);

private void Notify(string from, string to)
{
    // Iterate over a copy so an observer may unsubscribe itself while being notified.
    foreach (var observer in _observers.ToList())
        observer.OnStateChanged(this, from, to);
}
```

The subject stores only `IVehicleObserver` references, so any new observer class works without changing `Vehicle`. Subscribing twice is ignored and the loop runs over a copy, so no observer is called twice and an observer can leave during a notification. Observers only read; none changes a vehicle's state, so no update loop can start.

**Unit tests** ([`ObserverTests.cs`](CarRentalCli.Tests/ObserverTests.cs))

| Test | What it checks |
|---|---|
| `Every_subscribed_observer_is_notified_with_the_old_and_new_state` | Two observers both receive `C1:Available->Rented` |
| `An_unsubscribed_observer_is_not_notified_but_the_others_still_are` | The one that left gets nothing, the other still does |
| `A_rejected_transition_notifies_nobody` | A forbidden action raises no notification |
| `Subscribing_twice_does_not_notify_twice` | One event, one notification |
| `Concrete_observers_write_their_own_output_for_the_state_they_care_about` | The audit observer writes a line for each of 3 changes; the alert observer writes one line, for maintenance only |

### 2.3 Command

**Problem it solves here.** Rent, return and maintenance must be undoable, listed in a history, and run through the same path (so the proxy and the observers always apply). Each action becomes an object with `Execute` and `Undo`; the invoker keeps the successful ones on a stack. The business logic stays in the receiver (`IRentalService` and the vehicle states); a command only calls it.

**Class diagram**

```mermaid
classDiagram
    class IRentalCommand {
        <<interface>>
        +string Description
        +Execute()
        +Undo()
    }
    class RentCommand
    class ReturnCommand
    class SendToMaintenanceCommand
    class FinishMaintenanceCommand
    class CommandInvoker {
        <<Invoker>>
        -Stack~IRentalCommand~ _history
        +Run(IRentalCommand)
        +UndoLast() string
        +History
    }
    class IRentalService {
        <<Receiver interface>>
        +Rent(id, days, extras)
        +Return(id)
        +CancelRental(id)
        +Reinstate(id)
        +SendToMaintenance(id)
        +FinishMaintenance(id)
    }
    class ConsoleMenu {
        <<Client>>
    }
    IRentalCommand <|.. RentCommand
    IRentalCommand <|.. ReturnCommand
    IRentalCommand <|.. SendToMaintenanceCommand
    IRentalCommand <|.. FinishMaintenanceCommand
    CommandInvoker o-- IRentalCommand : history
    RentCommand --> IRentalService
    ReturnCommand --> IRentalService
    SendToMaintenanceCommand --> IRentalService
    FinishMaintenanceCommand --> IRentalService
    ConsoleMenu --> CommandInvoker
    ConsoleMenu ..> RentCommand : creates
```

Each command has an opposite for `Undo`: rent <-> cancel rental, return <-> reinstate (puts the rental back without charging again), send to maintenance <-> finish maintenance.

**Code** - [`Patterns/Command.cs`](CarRentalCli/Patterns/Command.cs)

```csharp
// RentCommand: an execute/undo pair that only calls the receiver
public void Execute() => _receiver.Rent(_vehicleId, _days, _extras);
public void Undo() => _receiver.CancelRental(_vehicleId);

// CommandInvoker: remembers only commands that succeeded
public void Run(IRentalCommand command)
{
    // If Execute throws, the command is not remembered and there is nothing to undo.
    command.Execute();
    _history.Push(command);
}

public string? UndoLast()
{
    if (!_history.TryPop(out var command))
        return null;

    command.Undo();
    return command.Description;
}
```

The invoker knows only `IRentalCommand`, so a new action is a new command class. Because a failed command never reaches the stack, undo never reverts something that did not happen, and the history gives undo in reverse order.

**Unit tests** ([`CommandTests.cs`](CarRentalCli.Tests/CommandTests.cs))

| Test | What it checks |
|---|---|
| `Execute_then_undo_restores_the_original_state_for_every_command` | Rent, maintenance and return each go back to the previous state after undo |
| `Undo_goes_back_one_command_at_a_time_in_reverse_order` | Three commands are undone newest first |
| `A_command_that_fails_is_not_added_to_the_history` | A rejected return leaves an empty history and `UndoLast()` returns null |
| `History_lists_the_commands_oldest_first` | Descriptions in execution order |
| `Commands_can_be_replaced_by_new_ones_without_touching_the_invoker` | A command defined in the test runs and undoes through the unchanged invoker |

### 2.4 How the patterns interact

A single menu action goes through all three behavioral patterns, and through the structural ones from Lab #3:

`ConsoleMenu` -> **Command** (`CommandInvoker.Run(RentCommand)`) -> **Proxy** (`AuthorizingRentalProxy`) -> `RentalService` (price from the **Decorators**, receipt from the Builder, CSV through the **Adapter**) -> `Vehicle.Rent()` -> **State** (`AvailableState` -> `RentedState`) -> **Observers** (`AuditLogObserver`, `MaintenanceAlertObserver`)

Undo travels the same way backwards: `UndoLast()` -> `CancelRental` -> the state moves back to Available -> the observers are told again.

| Test ([`InteractionBehavioralTests.cs`](CarRentalCli.Tests/InteractionBehavioralTests.cs)) | What it checks |
|---|---|
| `A_command_changes_the_state_and_the_change_is_announced_to_observers` | `RentCommand` leaves the vehicle in `RentedState`, the audit line is written |
| `Undoing_a_command_is_also_announced_to_observers` | Undo writes `Rented -> Available` |
| `A_command_blocked_by_the_proxy_changes_no_state_and_notifies_nobody` | A customer's maintenance command is rejected: state unchanged, no audit line, empty history |

**Behavior changes at runtime (advanced requirement A).** The user changes behavior while the program runs: vehicle states through the menu, the user role (menu option 8) and undo (option 6). Observers are subscribed and unsubscribed while the program runs: `Vehicle.Subscribe` and `Vehicle.Unsubscribe`, shown in section 6 of the demo and checked by the tests.

Output of `dotnet run -- --demo` (sections 1-4 are the Lab 3 demo, sections 5-8 are new):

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
  [audit] T1 Ford Transit: Available -> Rented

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
  [audit] T1 Ford Transit: Rented -> Available
  T1 returned by the clerk (proxy allowed it)

4. ADAPTER result: rentals.csv
------------------------------
Date,VehicleId,Category,Days,Total
2026-12-04 16:51,T1,Truck,2,229


5. STATE: Available -> Rented -> Available -> Maintenance -> Available
----------------------------------------------------------------------
  [audit] C1 Toyota Corolla: Available -> Rented
  rent C1 again: REJECTED - Vehicle C1 cannot be rented while it is in state Rented.
  [audit] C1 Toyota Corolla: Rented -> Available
  [audit] C1 Toyota Corolla: Available -> Maintenance
  [alert] C1 is out of service for maintenance.
  rent C1 while in maintenance: REJECTED - Vehicle C1 cannot be rented while it is in state Maintenance.
  [audit] C1 Toyota Corolla: Maintenance -> Available

6. OBSERVER: unsubscribe and subscribe the audit observer at runtime
--------------------------------------------------------------------
  audit is unsubscribed, renting and returning C2 prints no audit line:
  audit is subscribed again:
  [audit] C2 Skoda Octavia: Available -> Rented
  [audit] C2 Skoda Octavia: Rented -> Available

7. COMMAND -> PROXY -> SERVICE -> STATE -> OBSERVERS
----------------------------------------------------
  [audit] T1 Ford Transit: Available -> Rented

------------------------------------------
  TMPS CAR RENTAL - RECEIPT
------------------------------------------
  Vehicle:  Ford Transit (T1)
  Type:     Truck
  Days:     2
    - Ford Transit x 2 day(s): 205.00
    - GPS navigator: +8.00
  Total:    213.00 MDL
------------------------------------------
  [alert] C3 is out of service for maintenance.
  [audit] C3 Renault Clio: Available -> Maintenance
  history: Rent T1 for 2 day(s) | Send C3 to maintenance
  undo twice:
  [audit] C3 Renault Clio: Maintenance -> Available
  undone: Send C3 to maintenance
  [audit] T1 Ford Transit: Rented -> Available
  undone: Rent T1 for 2 day(s)
  history now has 0 entries

8. PROXY still guards the commands
----------------------------------
  customer sends C3 to maintenance: REJECTED - guest (Customer) is not allowed to send a vehicle to maintenance. Needs role Clerk.
  history has 0 entries, C3 is Available
```

### 2.5 Requirements checklist

| Requirement | How it is met |
|---|---|
| Three patterns with full structure | State (context, interface, 3 concrete states with transitions), Observer (subject, interface, 2 observers that subscribe and unsubscribe), Command (interface, 4 commands, invoker, receiver) |
| Patterns interact | Section 2.4 |
| Client depends on abstractions | `ConsoleMenu` -> `IRentalCommand`/`CommandInvoker`, `IRentalService`; `Vehicle` -> `IVehicleState`, `IVehicleObserver` |
| Open for extension | New state, observer or command: new classes only (a new state needs the existing state that leads to it to call it, which is inherent to State). |
| Builds on Lab 3 | Whole Lab 3 project reused: Proxy guards the commands, Decorator prices them, Adapter logs them; Factory Method and Builder from Lab 1 |
| Behavior changes at runtime | Section 2.4 |
| Unit tests, 2+ per pattern, one command | 33 tests (14 from Lab 3, 19 new), `dotnet test` |

## 3. Unit test run

```
Passed CarRentalCli.Tests.AdapterTests.Adapter_writes_the_header_when_it_is_created
Passed CarRentalCli.Tests.AdapterTests.Every_record_adds_exactly_one_row
Passed CarRentalCli.Tests.AdapterTests.Record_translates_our_call_into_one_csv_row
Passed CarRentalCli.Tests.CommandTests.A_command_that_fails_is_not_added_to_the_history
Passed CarRentalCli.Tests.CommandTests.Commands_can_be_replaced_by_new_ones_without_touching_the_invoker
Passed CarRentalCli.Tests.CommandTests.Execute_then_undo_restores_the_original_state_for_every_command
Passed CarRentalCli.Tests.CommandTests.History_lists_the_commands_oldest_first
Passed CarRentalCli.Tests.CommandTests.Undo_goes_back_one_command_at_a_time_in_reverse_order
Passed CarRentalCli.Tests.DecoratorTests.Catalog_builds_the_stack_from_codes_and_rejects_unknown_codes
Passed CarRentalCli.Tests.DecoratorTests.Catalog_finds_every_marked_decorator_without_being_edited
Passed CarRentalCli.Tests.DecoratorTests.Decorators_can_be_stacked_in_any_order_with_the_same_total
Passed CarRentalCli.Tests.DecoratorTests.Each_decorator_adds_its_own_cost_to_the_wrapped_quote
Passed CarRentalCli.Tests.DecoratorTests.Lines_list_the_base_price_and_every_extra_in_wrapping_order
Passed CarRentalCli.Tests.InteractionBehavioralTests.A_command_blocked_by_the_proxy_changes_no_state_and_notifies_nobody
Passed CarRentalCli.Tests.InteractionBehavioralTests.A_command_changes_the_state_and_the_change_is_announced_to_observers
Passed CarRentalCli.Tests.InteractionBehavioralTests.Undoing_a_command_is_also_announced_to_observers
Passed CarRentalCli.Tests.InteractionTests.A_blocked_return_changes_nothing_and_a_clerk_can_then_return
Passed CarRentalCli.Tests.InteractionTests.One_rent_call_goes_through_proxy_decorators_receipt_and_csv_adapter
Passed CarRentalCli.Tests.ObserverTests.An_unsubscribed_observer_is_not_notified_but_the_others_still_are
Passed CarRentalCli.Tests.ObserverTests.A_rejected_transition_notifies_nobody
Passed CarRentalCli.Tests.ObserverTests.Concrete_observers_write_their_own_output_for_the_state_they_care_about
Passed CarRentalCli.Tests.ObserverTests.Every_subscribed_observer_is_notified_with_the_old_and_new_state
Passed CarRentalCli.Tests.ObserverTests.Subscribing_twice_does_not_notify_twice
Passed CarRentalCli.Tests.ProxyTests.Clerk_can_return_and_the_call_reaches_the_real_service_unchanged
Passed CarRentalCli.Tests.ProxyTests.Customer_cannot_manage_maintenance_but_can_cancel_their_own_rental
Passed CarRentalCli.Tests.ProxyTests.Customer_cannot_return_a_vehicle_and_the_real_service_is_never_called
Passed CarRentalCli.Tests.ProxyTests.Customer_can_rent_and_gets_the_real_result_back
Passed CarRentalCli.Tests.ProxyTests.Proxy_follows_a_role_change_made_while_running
Passed CarRentalCli.Tests.StateTests.An_available_vehicle_cannot_be_returned_or_finish_maintenance
Passed CarRentalCli.Tests.StateTests.A_new_vehicle_starts_available
Passed CarRentalCli.Tests.StateTests.A_rented_vehicle_cannot_be_rented_again_or_sent_to_maintenance
Passed CarRentalCli.Tests.StateTests.A_vehicle_in_maintenance_cannot_be_rented_or_returned
Passed CarRentalCli.Tests.StateTests.Valid_transitions_walk_through_all_three_states

Test Run Successful.
Total tests: 33
Passed: 33
```

## 4. Conclusions

- **Harder than expected:** Undo. `Return` cannot be undone by calling `Rent` again, because that would price the rental and print a second receipt. That is why the receiver got two extra methods, `CancelRental` and `Reinstate`, that only move the state. Deciding who is the subject of the Observer was the other design question: one subject per vehicle is simple, but each observer must be subscribed to every vehicle (a loop in `Program.cs`).
- **Design differently:** Undo of a rent restores the vehicle to Available, which is right for the states we have; with a Reserved state, a Memento of the previous state would be a more honest undo. The state objects are created with `new` on each transition; they hold no data, so they could be shared singletons. The role rules in the proxy are still hard-coded per method.
- **Known limits:** The history lives in memory and is lost when the program ends. A rental that is undone still stays in `rentals.csv`, because the CSV is an append-only ledger.
