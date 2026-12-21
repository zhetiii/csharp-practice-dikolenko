using VendingMachines.Core.Services;

namespace VendingMachines.Tests.Services;

public class InventoryServiceTests
{
    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-05")]
    public void GetStock_ShouldReturnProductsAndQuantities_WhenMachineHasStock()
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");

        var productService = new ProductService();
        var service = new InventoryService(machineService, productService);
        service.SetStock("VM-001", "PR-001", 10);
        service.SetStock("VM-001", "PR-002", 5);

        var stock = service.GetStock("VM-001");

        Assert.Equal(2, stock.Count);
        Assert.Equal(10, stock[0].Quantity);
        Assert.Equal(5, stock[1].Quantity);
    }

    [Fact]
    [Trait("Story", "US-03")]
    public void GetStock_ShouldReturnZeroQuantity_WhenProductIsOutOfStock()
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");

        var productService = new ProductService();
        var service = new InventoryService(machineService, productService);
        service.SetStock("VM-001", "PR-001", 0);

        var stock = service.GetStock("VM-001");

        var item = Assert.Single(stock);
        Assert.Equal(0, item.Quantity);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-12")]
    public void GetStock_ShouldThrowException_WhenMachineDoesNotExist()
    {
        var machineService = new MachineService();
        var productService = new ProductService();
        var service = new InventoryService(machineService, productService);

        Assert.Throws<KeyNotFoundException>(() =>
            service.GetStock("VM-999"));
    }

    [Fact]
    [Trait("Story", "US-03")]
    public void SetStock_ShouldUpdateQuantity_WhenProductAlreadyExists()
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");

        var productService = new ProductService();
        var service = new InventoryService(machineService, productService);
        service.SetStock("VM-001", "PR-001", 10);

        service.SetStock("VM-001", "PR-001", 3);

        var item = Assert.Single(service.GetStock("VM-001"));
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    [Trait("Story", "US-03")]
    public void GetStock_ShouldReturnOnlySelectedMachineStock()
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");
        machineService.AddMachine("VM-002", "Москва, ул. Пушкина, 2");

        var productService = new ProductService();
        var service = new InventoryService(machineService, productService);
        service.SetStock("VM-001", "PR-001", 10);
        service.SetStock("VM-002", "PR-001", 20);

        var stock = service.GetStock("VM-001");

        var item = Assert.Single(stock);
        Assert.Equal(10, item.Quantity);
        Assert.Equal("VM-001", item.VendingMachineId);
    }

    [Fact]
    [Trait("Story", "US-03")]
    public void SetStock_ShouldThrowException_WhenQuantityIsNegative()
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");

        var productService = new ProductService();
        var service = new InventoryService(machineService, productService);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.SetStock("VM-001", "PR-001", -1));
    }
}