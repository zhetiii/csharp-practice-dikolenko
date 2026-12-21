using VendingMachines.Core.Services;

namespace VendingMachines.Tests.Services;

[Trait("Story", "US-04")]
public class SalesServiceTests
{
    private static (SalesService Sales, InventoryService Inventory) CreateService(
        int quantity = 5)
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");

        var productService = new ProductService();
        productService.AddProduct("PR-001", "Вода", 100m);

        var inventoryService = new InventoryService(machineService, productService);
        inventoryService.SetStock("VM-001", "PR-001", quantity);

        var salesService = new SalesService(productService, inventoryService);

        return (salesService, inventoryService);
    }

    [Fact]
    [Trait("TestStory", "TS-13")]
    public void Purchase_ShouldRegisterSaleAndReturnChange_WhenPaymentIsSufficient()
    {
        var (sales, inventory) = CreateService();

        var sale = sales.Purchase("VM-001", "PR-001", 150m);

        Assert.Equal(50m, sale.Change);
        Assert.Equal(150m, sale.PaidAmount);
        Assert.Single(sales.GetAllSales());
        Assert.Equal(4, Assert.Single(inventory.GetStock("VM-001")).Quantity);
    }

    [Fact]
    public void Purchase_ShouldDecreaseStockByOne_WhenPurchaseIsSuccessful()
    {
        var (sales, inventory) = CreateService();

        sales.Purchase("VM-001", "PR-001", 100m);

        var item = Assert.Single(inventory.GetStock("VM-001"));
        Assert.Equal(4, item.Quantity);
    }

    [Fact]
    [Trait("TestStory", "TS-07")]
    public void Purchase_ShouldSetStockToZero_WhenLastItemIsSold()
    {
        var (sales, inventory) = CreateService(quantity: 1);

        sales.Purchase("VM-001", "PR-001", 100m);

        var item = Assert.Single(inventory.GetStock("VM-001"));

        Assert.Equal(0, item.Quantity);
        Assert.Single(sales.GetAllSales());
    }

    [Fact]
    public void Purchase_ShouldReturnZeroChange_WhenPaymentEqualsPrice()
    {
        var (sales, _) = CreateService();

        var sale = sales.Purchase("VM-001", "PR-001", 100m);

        Assert.Equal(0m, sale.Change);
    }

    [Fact]
    public void Purchase_ShouldThrowException_WhenProductIsOutOfStock()
    {
        var (sales, inventory) = CreateService(quantity: 0);

        Assert.Throws<InvalidOperationException>(() =>
            sales.Purchase("VM-001", "PR-001", 50m));

        Assert.Empty(sales.GetAllSales());
        Assert.Equal(0, Assert.Single(inventory.GetStock("VM-001")).Quantity);
    }

    [Fact]
    [Trait("TestStory", "TS-06")]
    public void Purchase_ShouldThrowException_WhenPaymentIsInsufficient()
    {
        var (sales, inventory) = CreateService();

        Assert.Throws<InvalidOperationException>(() =>
            sales.Purchase("VM-001", "PR-001", 50m));

        Assert.Empty(sales.GetAllSales());
        Assert.Equal(5, Assert.Single(inventory.GetStock("VM-001")).Quantity);
    }

    [Fact]
    public void Purchase_ShouldThrowException_WhenPaymentIsNegative()
    {
        var (sales, _) = CreateService();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            sales.Purchase("VM-001", "PR-001", -10m));

        Assert.Empty(sales.GetAllSales());
    }

    [Fact]
    public void Purchase_ShouldThrowException_WhenMachineDoesNotExist()
    {
        var (sales, _) = CreateService();

        Assert.Throws<KeyNotFoundException>(() =>
            sales.Purchase("VM-999", "PR-001", 50m));
    }

    [Fact]
    public void Purchase_ShouldThrowException_WhenProductDoesNotExist()
    {
        var (sales, _) = CreateService();

        Assert.Throws<KeyNotFoundException>(() =>
            sales.Purchase("VM-001", "PR-999", 50m));
    }
}