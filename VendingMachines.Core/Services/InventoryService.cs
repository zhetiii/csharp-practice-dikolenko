using VendingMachines.Core.Entities;

namespace VendingMachines.Core.Services;

public class InventoryService
{
    private readonly List<InventoryItem> _inventory = new();
    private readonly MachineService _machineService;
    private readonly ProductService _productService;

    public InventoryService(
        MachineService machineService,
        ProductService productService)
    {
        _machineService = machineService
            ?? throw new ArgumentNullException(nameof(machineService));

        _productService = productService
            ?? throw new ArgumentNullException(nameof(productService));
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

    public void RefillStock(string machineId, string productId, int quantity)
    {
        EnsureMachineExists(machineId);

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Количество пополнения должно быть положительным.");

        var productExists = _productService.GetAllProducts().Any(product =>
            string.Equals(product.Id, productId, StringComparison.OrdinalIgnoreCase));

        if (!productExists)
            throw new KeyNotFoundException(
                $"Товар с идентификатором '{productId}' не найден в каталоге.");

        var existingItem = _inventory.FirstOrDefault(item =>
            string.Equals(item.VendingMachineId, machineId, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(item.ProductId, productId, StringComparison.OrdinalIgnoreCase));

        if (existingItem is null)
            throw new KeyNotFoundException(
                $"Товар '{productId}' отсутствует в запасах автомата '{machineId}'.");

        SetStock(machineId, productId, checked(existingItem.Quantity + quantity));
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
