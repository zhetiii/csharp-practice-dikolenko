using VendingMachines.Core.Services;

namespace VendingMachines.Tests.Services;

public class ProductServiceTests
{
    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-03")]
    public void AddProduct_ShouldAddProduct_WhenDataIsValid()
    {
        var service = new ProductService();

        service.AddProduct("PR-001", "Вода", 100m);

        var products = service.GetAllProducts();

        Assert.Single(products);
        Assert.Equal("PR-001", products[0].Id);
        Assert.Equal("Вода", products[0].Name);
        Assert.Equal(100m, products[0].Price);
    }

    [Fact]
    [Trait("Story", "US-02")]
    public void AddProduct_ShouldThrowException_WhenIdAlreadyExists()
    {
        var service = new ProductService();

        service.AddProduct("PR-001", "Вода", 100m);

        Assert.Throws<InvalidOperationException>(() =>
            service.AddProduct("PR-001", "Сок", 150m));
    }

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-04")]
    public void AddProduct_ShouldThrowException_WhenPriceIsZero()
    {
        var service = new ProductService();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.AddProduct("PR-001", "Вода", 0m));
    }

    [Fact]
    [Trait("Story", "US-02")]
    public void AddProduct_ShouldThrowException_WhenPriceIsNegative()
    {
        var service = new ProductService();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.AddProduct("PR-001", "Вода", -10m));
    }

    [Fact]
    [Trait("Story", "US-02")]
    public void AddProduct_ShouldThrowException_WhenNameIsEmpty()
    {
        var service = new ProductService();

        Assert.Throws<ArgumentException>(() =>
            service.AddProduct("PR-001", "", 100m));
    }

    [Fact]
    [Trait("Story", "US-02")]
    public void GetAllProducts_ShouldReturnAllAddedProducts()
    {
        var service = new ProductService();

        service.AddProduct("PR-001", "Вода", 100m);
        service.AddProduct("PR-002", "Сок", 150m);

        var products = service.GetAllProducts();

        Assert.Equal(2, products.Count);
    }
}
