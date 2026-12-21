namespace VendingMachines.Core.Entities;

public class VendingMachine
{
    public string Id { get; }
    public string Address { get; }

    public VendingMachine(string id, string address)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Идентификатор автомата не может быть пустым.", nameof(id));

        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Адрес автомата не может быть пустым.", nameof(address));

        Id = id;
        Address = address;
    }
}