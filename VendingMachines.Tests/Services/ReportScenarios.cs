using VendingMachines.Core.Services;
using Xunit;

namespace VendingMachines.Tests.Services;

public class ReportScenarios
{
    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-10")]
    public void TS10_GetSalesReport_TwoSales_TotalCalculated()
    {
        var machineService = new MachineService();
        machineService.AddMachine("VM-001", "Москва, ул. Ленина, 1");

        var productService = new ProductService();
        productService.AddProduct("PR-001", "Вода", 100m);
        productService.AddProduct("PR-002", "Сок", 150m);

        var inventoryService = new InventoryService(
            machineService,
            productService);

        inventoryService.SetStock("VM-001", "PR-001", 5);
        inventoryService.SetStock("VM-001", "PR-002", 5);

        var salesService = new SalesService(
            productService,
            inventoryService);

        salesService.Purchase("VM-001", "PR-001", 100m);
        salesService.Purchase("VM-001", "PR-002", 150m);

        var report = salesService.GetSalesReport();

        Assert.Equal(2, report.Sales.Count);
        Assert.Equal(250m, report.TotalAmount);
    }

    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-11")]
    public void TS11_GetSalesReport_NoSales_EmptyReport()
    {
        var machineService = new MachineService();
        var productService = new ProductService();
        var inventoryService = new InventoryService(
            machineService,
            productService);

        var salesService = new SalesService(
            productService,
            inventoryService);

        var report = salesService.GetSalesReport();

        Assert.Empty(report.Sales);
        Assert.Equal(0m, report.TotalAmount);
    }
}