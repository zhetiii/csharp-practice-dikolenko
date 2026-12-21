using VendingMachines.Core.Services;

namespace VendingMachines.Tests.Services;

[Trait("Story", "US-05")]
public class RefillStockTests
{
    private static InventoryService CreateService(
        out ProductService productService)
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");

        productService = new ProductService();
        productService.AddProduct("PR-001", "Вода", 50m);

        var inventoryService = new InventoryService(
            machineService,
            productService);

        inventoryService.SetStock("VM-001", "PR-001", 5);

        return inventoryService;
    }

    [Fact]
    [Trait("TestStory", "TS-08")]
    public void RefillStock_ShouldIncreaseQuantity_WhenRefillQuantityIsPositive()
    {
        var service = CreateService(out _);

        service.RefillStock("VM-001", "PR-001", 10);

        var item = Assert.Single(service.GetStock("VM-001"));
        Assert.Equal(15, item.Quantity);
    }

    [Fact]
    [Trait("TestStory", "TS-09")]
    public void RefillStock_ShouldThrowException_WhenQuantityIsZero()
    {
        var service = CreateService(out _);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.RefillStock("VM-001", "PR-001", 0));

        var item = Assert.Single(service.GetStock("VM-001"));
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    [Trait("TestStory", "TS-09")]
    public void RefillStock_ShouldThrowException_WhenQuantityIsNegative()
    {
        var service = CreateService(out _);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.RefillStock("VM-001", "PR-001", -5));

        var item = Assert.Single(service.GetStock("VM-001"));
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void RefillStock_ShouldThrowException_WhenProductDoesNotExistInCatalog()
    {
        var service = CreateService(out _);

        service.SetStock("VM-001", "PR-002", 3);

        Assert.Throws<KeyNotFoundException>(() =>
            service.RefillStock("VM-001", "PR-002", 5));

        var stock = service.GetStock("VM-001");
        Assert.Equal(5, stock[0].Quantity);
        Assert.Equal(3, stock[1].Quantity);
    }

    [Fact]
    public void RefillStock_ShouldThrowException_WhenProductIsNotInMachineStock()
    {
        var service = CreateService(out var productService);
        productService.AddProduct("PR-002", "Сок", 100m);

        Assert.Throws<KeyNotFoundException>(() =>
            service.RefillStock("VM-001", "PR-002", 5));

        var item = Assert.Single(service.GetStock("VM-001"));

        Assert.Equal("PR-001", item.ProductId);
        Assert.Equal(5, item.Quantity);
    }
}
