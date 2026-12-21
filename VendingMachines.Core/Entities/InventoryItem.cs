namespace VendingMachines.Core.Entities;

public class InventoryItem
{
    public string VendingMachineId { get; }
    public string ProductId { get; }
    public int Quantity { get; }

    public InventoryItem(string vendingMachineId, string productId, int quantity)
    {
        if (string.IsNullOrWhiteSpace(vendingMachineId))
            throw new ArgumentException("Идентификатор автомата не может быть пустым.", nameof(vendingMachineId));

        if (string.IsNullOrWhiteSpace(productId))
            throw new ArgumentException("Идентификатор товара не может быть пустым.", nameof(productId));

        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Количество товара не может быть отрицательным.");

        VendingMachineId = vendingMachineId;
        ProductId = productId;
        Quantity = quantity;
    }
}
