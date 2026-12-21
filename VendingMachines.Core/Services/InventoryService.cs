using VendingMachines.Core.Entities;

namespace VendingMachines.Core.Services;

public class InventoryService
{
    private readonly List<InventoryItem> _inventory = new();
    private readonly MachineService _machineService;

    public InventoryService(MachineService machineService)
    {
        _machineService = machineService
            ?? throw new ArgumentNullException(nameof(machineService));
    }

    public void SetStock(string machineId, string productId, int quantity)
    {
        EnsureMachineExists(machineId);

        var item = new InventoryItem(machineId, productId, quantity);

        var existingItem = _inventory.FirstOrDefault(x =>
            string.Equals(x.VendingMachineId, machineId, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(x.ProductId, productId, StringComparison.OrdinalIgnoreCase));

        if (existingItem is not null)
            _inventory.Remove(existingItem);

        _inventory.Add(item);
    }

    public IReadOnlyList<InventoryItem> GetStock(string machineId)
    {
        EnsureMachineExists(machineId);

        return _inventory
            .Where(item => string.Equals(
                item.VendingMachineId,
                machineId,
                StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    private void EnsureMachineExists(string machineId)
    {
        var machineExists = _machineService.GetAllMachines().Any(machine =>
            string.Equals(machine.Id, machineId, StringComparison.OrdinalIgnoreCase));

        if (!machineExists)
            throw new KeyNotFoundException(
                $"Торговый автомат с идентификатором '{machineId}' не найден.");
    }
}