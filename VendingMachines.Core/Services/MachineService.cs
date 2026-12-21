using VendingMachines.Core.Entities;

namespace VendingMachines.Core.Services;

public class MachineService
{
    private readonly List<VendingMachine> _machines = new();

    public void AddMachine(string id, string address)
    {
        if (_machines.Any(machine =>
                string.Equals(machine.Id, id, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Автомат с идентификатором '{id}' уже существует.");
        }

        var machine = new VendingMachine(id, address);
        _machines.Add(machine);
    }

    public IReadOnlyList<VendingMachine> GetAllMachines()
    {
        return _machines.AsReadOnly();
    }
}