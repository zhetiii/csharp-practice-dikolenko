namespace VendingMachines.Core.Entities;

public class Sale
{
    public string Id { get; }
    public string VendingMachineId { get; }
    public string ProductId { get; }
    public int Quantity { get; }
    public decimal PaidAmount { get; }
    public decimal Change { get; }
    public DateTime SaleDate { get; }

    public Sale(
        string id,
        string vendingMachineId,
        string productId,
        int quantity,
        decimal paidAmount,
        decimal change)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Идентификатор продажи не может быть пустым.", nameof(id));

        if (string.IsNullOrWhiteSpace(vendingMachineId))
            throw new ArgumentException("Идентификатор автомата не может быть пустым.", nameof(vendingMachineId));

        if (string.IsNullOrWhiteSpace(productId))
            throw new ArgumentException("Идентификатор товара не может быть пустым.", nameof(productId));

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Количество товара должно быть положительным.");

        if (paidAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(paidAmount), "Внесённая сумма не может быть отрицательной.");

        if (change < 0)
            throw new ArgumentOutOfRangeException(nameof(change), "Сдача не может быть отрицательной.");

        Id = id;
        VendingMachineId = vendingMachineId;
        ProductId = productId;
        Quantity = quantity;
        PaidAmount = paidAmount;
        Change = change;
        SaleDate = DateTime.UtcNow;
    }
}