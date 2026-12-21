using VendingMachines.Core.Services;

namespace VendingMachines.Tests.Services;

public class MachineServiceTests
{
    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-01")]
    public void AddMachine_ShouldAddMachine_WhenIdIsUnique()
    {
        var service = new MachineService();

        service.AddMachine("VM-001", "Москва, ул. Тверская, 1");

        var machines = service.GetAllMachines();

        Assert.Single(machines);
        Assert.Equal("VM-001", machines[0].Id);
        Assert.Equal("Москва, ул. Тверская, 1", machines[0].Address);
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-02")]
    public void AddMachine_ShouldThrowException_WhenIdAlreadyExists()
    {
        var service = new MachineService();

        service.AddMachine("VM-001", "Москва, ул. Тверская, 1");

        Assert.Throws<InvalidOperationException>(() =>
            service.AddMachine("VM-001", "Москва, ул. Арбат, 10"));
    }

    [Fact]
    [Trait("Story", "US-01")]
    public void GetAllMachines_ShouldReturnAllAddedMachines()
    {
        var service = new MachineService();

        service.AddMachine("VM-001", "Москва, ул. Тверская, 1");
        service.AddMachine("VM-002", "Москва, ул. Арбат, 10");

        var machines = service.GetAllMachines();

        Assert.Equal(2, machines.Count);
    }
}