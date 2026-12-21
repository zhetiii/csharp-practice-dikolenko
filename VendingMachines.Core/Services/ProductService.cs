using VendingMachines.Core.Entities;

namespace VendingMachines.Core.Services;

public class ProductService
{
    private readonly List<Product> _products = new();

    public void AddProduct(string id, string name, decimal price)
    {
        if (_products.Any(product =>
                string.Equals(product.Id, id, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Товар с идентификатором '{id}' уже существует.");
        }

        var product = new Product(id, name, price);
        _products.Add(product);
    }

    public IReadOnlyList<Product> GetAllProducts()
    {
        return _products.AsReadOnly();
    }
}
