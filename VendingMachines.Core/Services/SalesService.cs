using VendingMachines.Core.Entities;

namespace VendingMachines.Core.Services;

public class SalesService
{
    private readonly List<Sale> _sales = new();
    private readonly ProductService _productService;
    private readonly InventoryService _inventoryService;

    public SalesService(
        ProductService productService,
        InventoryService inventoryService)
    {
        _productService = productService
            ?? throw new ArgumentNullException(nameof(productService));

        _inventoryService = inventoryService
            ?? throw new ArgumentNullException(nameof(inventoryService));
    }

    public Sale Purchase(
        string machineId,
        string productId,
        decimal paidAmount)
    {
        if (paidAmount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(paidAmount),
                "Внесённая сумма не может быть отрицательной.");

        var product = _productService.GetAllProducts()
            .FirstOrDefault(x =>
                string.Equals(x.Id, productId, StringComparison.OrdinalIgnoreCase));

        if (product is null)
            throw new KeyNotFoundException(
                $"Товар с идентификатором '{productId}' не найден.");

        var stock = _inventoryService.GetStock(machineId);

        var item = stock.FirstOrDefault(x =>
            string.Equals(x.ProductId, productId, StringComparison.OrdinalIgnoreCase));

        if (item is null || item.Quantity == 0)
            throw new InvalidOperationException(
                "Товар отсутствует в торговом автомате.");

        if (paidAmount < product.Price)
            throw new InvalidOperationException(
                "Внесённой суммы недостаточно для покупки.");

        var change = paidAmount - product.Price;

        var sale = new Sale(
            Guid.NewGuid().ToString(),
            machineId,
            productId,
            1,
            paidAmount,
            change);

        _inventoryService.SetStock(
            machineId,
            productId,
            item.Quantity - 1);

        _sales.Add(sale);

        return sale;
    }

    public IReadOnlyList<Sale> GetAllSales()
    {
        return _sales.AsReadOnly();
    }


    public SalesReport GetSalesReport()
    {
        return new SalesReport(GetAllSales());
    }

}