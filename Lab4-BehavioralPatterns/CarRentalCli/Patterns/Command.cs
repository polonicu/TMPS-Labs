using CarRentalCli.Domain;

namespace CarRentalCli.Patterns;

/// <summary>
/// COMMAND: Command interface.
/// A user action as an object: it can be run, remembered in a history and undone.
/// </summary>
public interface IRentalCommand
{
    string Description { get; }
    void Execute();
    void Undo();
}

/// <summary>COMMAND: Concrete Command. Rent a vehicle; undo cancels the rental. The receiver does the work.</summary>
public class RentCommand : IRentalCommand
{
    private readonly IRentalService _receiver;
    private readonly string _vehicleId;
    private readonly int _days;
    private readonly IReadOnlyCollection<string> _extras;

    public RentCommand(IRentalService receiver, string vehicleId, int days, IReadOnlyCollection<string> extras)
    {
        _receiver = receiver;
        _vehicleId = vehicleId;
        _days = days;
        _extras = extras;
    }

    public string Description => $"Rent {_vehicleId} for {_days} day(s)";

    public void Execute() => _receiver.Rent(_vehicleId, _days, _extras);

    public void Undo() => _receiver.CancelRental(_vehicleId);
}

/// <summary>COMMAND: Concrete Command. Return a vehicle; undo puts the rental back without charging again.</summary>
public class ReturnCommand : IRentalCommand
{
    private readonly IRentalService _receiver;
    private readonly string _vehicleId;

    public ReturnCommand(IRentalService receiver, string vehicleId)
    {
        _receiver = receiver;
        _vehicleId = vehicleId;
    }

    public string Description => $"Return {_vehicleId}";

    public void Execute() => _receiver.Return(_vehicleId);

    public void Undo() => _receiver.Reinstate(_vehicleId);
}

/// <summary>COMMAND: Concrete Command. Send a vehicle to maintenance; undo brings it back.</summary>
public class SendToMaintenanceCommand : IRentalCommand
{
    private readonly IRentalService _receiver;
    private readonly string _vehicleId;

    public SendToMaintenanceCommand(IRentalService receiver, string vehicleId)
    {
        _receiver = receiver;
        _vehicleId = vehicleId;
    }

    public string Description => $"Send {_vehicleId} to maintenance";

    public void Execute() => _receiver.SendToMaintenance(_vehicleId);

    public void Undo() => _receiver.FinishMaintenance(_vehicleId);
}

/// <summary>COMMAND: Concrete Command. Bring a vehicle back from maintenance; undo sends it there again.</summary>
public class FinishMaintenanceCommand : IRentalCommand
{
    private readonly IRentalService _receiver;
    private readonly string _vehicleId;

    public FinishMaintenanceCommand(IRentalService receiver, string vehicleId)
    {
        _receiver = receiver;
        _vehicleId = vehicleId;
    }

    public string Description => $"Finish maintenance of {_vehicleId}";

    public void Execute() => _receiver.FinishMaintenance(_vehicleId);

    public void Undo() => _receiver.SendToMaintenance(_vehicleId);
}

/// <summary>
/// COMMAND: Invoker. Runs commands and keeps the ones that succeeded on a stack, so the
/// last action can be undone, then the one before it, and so on. It knows only IRentalCommand.
/// </summary>
public class CommandInvoker
{
    private readonly Stack<IRentalCommand> _history = new();

    public IReadOnlyList<string> History => _history.Reverse().Select(c => c.Description).ToList();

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
}
