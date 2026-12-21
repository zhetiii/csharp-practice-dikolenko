using VendingMachines.Core.Services;

var machineService = new MachineService();
var productService = new ProductService();

var inventoryService = new InventoryService(
    machineService,
    productService);

var salesService = new SalesService(
    productService,
    inventoryService);

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.Clear();

    Console.WriteLine("==================================");
    Console.WriteLine("     СЕТЬ ТОРГОВЫХ АВТОМАТОВ");
    Console.WriteLine("==================================");
    Console.WriteLine("1. Управление торговыми автоматами");
    Console.WriteLine("2. Каталог товаров");
    Console.WriteLine("3. Управление запасами");
    Console.WriteLine("4. Продажа товаров");
    Console.WriteLine("5. Пополнение запасов");
    Console.WriteLine("6. Отчёт о продажах");
    Console.WriteLine("0. Выход");
    Console.WriteLine("==================================");
    Console.Write("Выберите пункт меню: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ManageMachines(machineService);
            break;

        case "2":
            ManageProducts(productService);
            break;

        case "3":
            ManageInventory(
                machineService,
                productService,
                inventoryService);
            break;

        case "4":
            ManageSales(
                machineService,
                productService,
                salesService);
            break;

        case "5":
            ManageRefill(
                machineService,
                productService,
                inventoryService);
            break;

        case "6":
            ShowSalesReport(salesService, productService);
            break;

        case "0":
            Console.WriteLine("Завершение работы программы.");
            return;

        default:
            Console.WriteLine("Некорректный пункт меню.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Нажмите любую клавишу для продолжения...");
    Console.ReadKey();
}

static void ManageMachines(MachineService machineService)
{
    while (true)
    {
        Console.Clear();

        Console.WriteLine("=== УПРАВЛЕНИЕ ТОРГОВЫМИ АВТОМАТАМИ ===");
        Console.WriteLine("1. Добавить автомат");
        Console.WriteLine("2. Показать все автоматы");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите действие: ");

        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.Write("Введите ID автомата: ");
                    var id = Console.ReadLine() ?? string.Empty;

                    Console.Write("Введите адрес автомата: ");
                    var address = Console.ReadLine() ?? string.Empty;

                    machineService.AddMachine(id, address);

                    Console.WriteLine("Автомат успешно добавлен!");
                    break;

                case "2":
                    var machines = machineService.GetAllMachines();

                    Console.WriteLine("\nЗарегистрированные автоматы:");

                    if (machines.Count == 0)
                    {
                        Console.WriteLine("Автоматы пока не добавлены.");
                    }
                    else
                    {
                        foreach (var machine in machines)
                        {
                            Console.WriteLine(
                                $"ID: {machine.Id} | Адрес: {machine.Address}");
                        }
                    }

                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Некорректный пункт меню.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}

static void ManageProducts(ProductService productService)
{
    while (true)
    {
        Console.Clear();

        Console.WriteLine("=== КАТАЛОГ ТОВАРОВ ===");
        Console.WriteLine("1. Добавить товар");
        Console.WriteLine("2. Показать все товары");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите действие: ");

        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.Write("Введите ID товара: ");
                    var id = Console.ReadLine() ?? string.Empty;

                    Console.Write("Введите название товара: ");
                    var name = Console.ReadLine() ?? string.Empty;

                    Console.Write("Введите цену товара: ");
                    if (!decimal.TryParse(
                            Console.ReadLine(),
                            out var price))
                    {
                        Console.WriteLine("Некорректный формат цены.");
                        break;
                    }

                    productService.AddProduct(id, name, price);

                    Console.WriteLine("Товар успешно добавлен!");
                    break;

                case "2":
                    var products = productService.GetAllProducts();

                    Console.WriteLine("\nКаталог товаров:");

                    if (products.Count == 0)
                    {
                        Console.WriteLine("Товары пока не добавлены.");
                    }
                    else
                    {
                        foreach (var product in products)
                        {
                            Console.WriteLine(
                                $"ID: {product.Id} | " +
                                $"Название: {product.Name} | " +
                                $"Цена: {product.Price:F2} руб.");
                        }
                    }

                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Некорректный пункт меню.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}

static void ManageInventory(
    MachineService machineService,
    ProductService productService,
    InventoryService inventoryService)
{
    while (true)
    {
        Console.Clear();

        Console.WriteLine("=== УПРАВЛЕНИЕ ОСТАТКАМИ ===");
        Console.WriteLine("1. Установить начальное количество товара");
        Console.WriteLine("2. Показать остатки автомата");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите действие: ");

        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nСписок автоматов:");

                    foreach (var machine in machineService.GetAllMachines())
                    {
                        Console.WriteLine(
                            $"ID: {machine.Id} | Адрес: {machine.Address}");
                    }

                    Console.Write("\nВведите ID автомата: ");
                    var machineId = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("\nСписок товаров:");

                    foreach (var product in productService.GetAllProducts())
                    {
                        Console.WriteLine(
                            $"ID: {product.Id} | " +
                            $"Название: {product.Name} | " +
                            $"Цена: {product.Price:F2} руб.");
                    }

                    Console.Write("\nВведите ID товара: ");
                    var productId = Console.ReadLine() ?? string.Empty;

                    if (!productService.GetAllProducts()
                        .Any(product => string.Equals(
                            product.Id,
                            productId,
                            StringComparison.OrdinalIgnoreCase)))
                    {
                        throw new InvalidOperationException(
                            "Товар с таким ID не найден в каталоге.");
                    }

                    Console.Write("Введите количество товара: ");

                    if (!int.TryParse(Console.ReadLine(), out var quantity))
                    {
                        Console.WriteLine("Некорректный формат количества.");
                        break;
                    }

                    inventoryService.SetStock(
                        machineId,
                        productId,
                        quantity);

                    Console.WriteLine("Начальное количество успешно установлено!");
                    break;

                case "2":
                    Console.WriteLine("\nСписок автоматов:");

                    foreach (var machine in machineService.GetAllMachines())
                    {
                        Console.WriteLine(
                            $"ID: {machine.Id} | Адрес: {machine.Address}");
                    }

                    Console.Write("\nВведите ID автомата: ");
                    var selectedMachineId =
                        Console.ReadLine() ?? string.Empty;

                    var stock = inventoryService.GetStock(selectedMachineId);

                    Console.WriteLine("\nОстатки автомата:");

                    if (stock.Count == 0)
                    {
                        Console.WriteLine("В автомате пока нет товаров.");
                    }
                    else
                    {
                        foreach (var item in stock)
                        {
                            var product = productService.GetAllProducts()
                                .FirstOrDefault(p =>
                                    string.Equals(
                                        p.Id,
                                        item.ProductId,
                                        StringComparison.OrdinalIgnoreCase));

                            var productName = product?.Name ?? item.ProductId;

                            Console.WriteLine(
                                $"Товар: {productName} | " +
                                $"ID: {item.ProductId} | " +
                                $"Количество: {item.Quantity}");
                        }
                    }

                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Некорректный пункт меню.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}

static void ManageSales(
    MachineService machineService,
    ProductService productService,
    SalesService salesService)
{
    while (true)
    {
        Console.Clear();

        Console.WriteLine("=== ПРОДАЖА ТОВАРОВ ===");
        Console.WriteLine("1. Купить товар");
        Console.WriteLine("2. Показать историю продаж");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите действие: ");

        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nСписок автоматов:");

                    foreach (var machine in machineService.GetAllMachines())
                    {
                        Console.WriteLine(
                            $"ID: {machine.Id} | Адрес: {machine.Address}");
                    }

                    Console.Write("\nВведите ID автомата: ");
                    var machineId = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("\nДоступные товары:");

                    foreach (var product in productService.GetAllProducts())
                    {
                        Console.WriteLine(
                            $"ID: {product.Id} | " +
                            $"Название: {product.Name} | " +
                            $"Цена: {product.Price:F2} руб.");
                    }

                    Console.Write("\nВведите ID товара: ");
                    var productId = Console.ReadLine() ?? string.Empty;

                    Console.Write("Внесите сумму оплаты: ");

                    if (!decimal.TryParse(
                            Console.ReadLine(),
                            out var paidAmount))
                    {
                        Console.WriteLine("Некорректный формат суммы.");
                        break;
                    }

                    var sale = salesService.Purchase(
                        machineId,
                        productId,
                        paidAmount);

                    var purchasedProduct = productService.GetAllProducts()
                        .First(product =>
                            string.Equals(
                                product.Id,
                                sale.ProductId,
                                StringComparison.OrdinalIgnoreCase));

                    Console.WriteLine("\nПокупка успешно совершена!");
                    Console.WriteLine($"Товар: {purchasedProduct.Name}");
                    Console.WriteLine($"Оплачено: {sale.PaidAmount:F2} руб.");
                    Console.WriteLine($"Сдача: {sale.Change:F2} руб.");
                    break;

                case "2":
                    var sales = salesService.GetAllSales();

                    Console.WriteLine("\nИстория продаж:");

                    if (sales.Count == 0)
                    {
                        Console.WriteLine("Продаж пока нет.");
                    }
                    else
                    {
                        foreach (var saleItem in sales)
                        {
                            var product = productService.GetAllProducts()
                                .FirstOrDefault(p =>
                                    string.Equals(
                                        p.Id,
                                        saleItem.ProductId,
                                        StringComparison.OrdinalIgnoreCase));

                            var productName = product?.Name ?? saleItem.ProductId;

                            Console.WriteLine(
                                $"Товар: {productName} | " +
                                $"Автомат: {saleItem.VendingMachineId} | " +
                                $"Оплата: {saleItem.PaidAmount:F2} руб. | " +
                                $"Сдача: {saleItem.Change:F2} руб.");
                        }
                    }

                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Некорректный пункт меню.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}

static void ManageRefill(
    MachineService machineService,
    ProductService productService,
    InventoryService inventoryService)
{
    while (true)
    {
        Console.Clear();

        Console.WriteLine("=== ПОПОЛНЕНИЕ ЗАПАСОВ ===");
        Console.WriteLine("1. Пополнить товар");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите действие: ");

        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nСписок автоматов:");

                    foreach (var machine in machineService.GetAllMachines())
                    {
                        Console.WriteLine(
                            $"ID: {machine.Id} | Адрес: {machine.Address}");
                    }

                    Console.Write("\nВведите ID автомата: ");
                    var machineId = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("\nСписок товаров:");

                    foreach (var product in productService.GetAllProducts())
                    {
                        Console.WriteLine(
                            $"ID: {product.Id} | " +
                            $"Название: {product.Name}");
                    }

                    Console.Write("\nВведите ID товара: ");
                    var productId = Console.ReadLine() ?? string.Empty;

                    Console.Write("Введите количество для пополнения: ");

                    if (!int.TryParse(
                            Console.ReadLine(),
                            out var quantity))
                    {
                        Console.WriteLine("Некорректный формат количества.");
                        break;
                    }

                    inventoryService.RefillStock(
                        machineId,
                        productId,
                        quantity);

                    Console.WriteLine("Запасы успешно пополнены!");

                    var updatedStock = inventoryService.GetStock(machineId)
                        .First(item =>
                            string.Equals(
                                item.ProductId,
                                productId,
                                StringComparison.OrdinalIgnoreCase));

                    Console.WriteLine(
                        $"Новое количество товара: {updatedStock.Quantity}");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Некорректный пункт меню.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}

static void ShowSalesReport(
    SalesService salesService,
    ProductService productService)
{
    Console.Clear();

    Console.WriteLine("=== ОТЧЁТ О ПРОДАЖАХ ===");

    var report = salesService.GetSalesReport();

    if (report.Sales.Count == 0)
    {
        Console.WriteLine("\nПродаж пока нет.");
    }
    else
    {
        Console.WriteLine("\nСписок продаж:");

        foreach (var sale in report.Sales)
        {
            var product = productService.GetAllProducts()
                .FirstOrDefault(p =>
                    string.Equals(
                        p.Id,
                        sale.ProductId,
                        StringComparison.OrdinalIgnoreCase));

            var productName = product?.Name ?? sale.ProductId;

            Console.WriteLine(
                $"Товар: {productName} | " +
                $"Автомат: {sale.VendingMachineId} | " +
                $"Оплата: {sale.PaidAmount:F2} руб. | " +
                $"Сдача: {sale.Change:F2} руб. | " +
                $"Дата: {sale.SaleDate}");
        }
    }

    Console.WriteLine("\n--------------------------------");
    Console.WriteLine(
        $"Общая сумма продаж: {report.TotalAmount:F2} руб.");
    Console.WriteLine("--------------------------------");

    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
    Console.ReadKey();
}
