
namespace VendingMachines.Core.Entities;

public class Product
{
    public string Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public Product(string id, string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Идентификатор товара не может быть пустым.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название товара не может быть пустым.", nameof(name));

        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Цена товара должна быть положительной.");

        Id = id;
        Name = name;
        Price = price;
    }
}
