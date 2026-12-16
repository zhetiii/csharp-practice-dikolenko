# Архитектура: Сеть торговых автоматов

## 1. Обзор

Приложение «Сеть торговых автоматов» — консольная система для управления сетью торговых автоматов, каталогом товаров, запасами и продажами. Администратор управляет автоматами и каталогом товаров, оператор контролирует остатки и пополняет запасы, покупатель приобретает товары. Архитектура разделяет бизнес-логику, пользовательский интерфейс и тестирование: Core содержит правила предметной области, App отвечает за взаимодействие с пользователем и хранение данных, Tests проверяет бизнес-логику.

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `VendingMachines.Core` | classlib | Сущности предметной области, бизнес-правила, сервисы и интерфейсы репозиториев | — |
| `VendingMachines.App` | console | Консольное меню, обработка ввода, вывод результатов, JSON-хранилище | `Core` |
| `VendingMachines.Tests` | xUnit | Модульные и сценарные тесты бизнес-логики | `Core` |

**Правило зависимостей:** Core не зависит от App, Console, файловой системы и внешних сервисов. App реализует пользовательский интерфейс и хранение данных. Tests проверяет Core независимо от консольного приложения.

## 3. Компоненты

```mermaid
flowchart TD
    User(["Пользователь"])
    subgraph App["VendingMachines.App"]
        Menu["ConsoleMenu"]
        Input["Обработка ввода"]
        Json["JSON-хранилище"]
    end
    subgraph Core["VendingMachines.Core"]
        MachineService["MachineService"]
        ProductService["ProductService"]
        InventoryService["InventoryService"]
        SalesService["SalesService"]
        Domain["Сущности предметной области"]
        Interfaces["Интерфейсы репозиториев"]
    end
    Tests["VendingMachines.Tests"]

    User --> Menu
    Menu --> Input
    Input --> MachineService
    Input --> ProductService
    Input --> InventoryService
    Input --> SalesService
    MachineService --> Domain
    ProductService --> Domain
    InventoryService --> Domain
    SalesService --> Domain
    MachineService --> Interfaces
    ProductService --> Interfaces
    InventoryService --> Interfaces
    SalesService --> Interfaces
    Json -. "реализует интерфейсы" .-> Interfaces
    Tests --> Core
```

## 4. Модель предметной области

Основные сущности:

- `VendingMachine` — торговый автомат: уникальный идентификатор и адрес.
- `Product` — товар: идентификатор, название и цена.
- `InventoryItem` — остаток конкретного товара в конкретном автомате.
- `Sale` — запись о продаже: автомат, товар, количество, цена продажи, внесённая сумма, сдача и дата операции.

Основные сервисы:

- `MachineService` — добавление и просмотр торговых автоматов.
- `ProductService` — добавление и просмотр товаров каталога.
- `InventoryService` — просмотр и пополнение запасов.
- `SalesService` — проведение продажи, проверка оплаты, списание товара и формирование отчёта.

Интерфейсы репозиториев:

- `IMachineRepository`
- `IProductRepository`
- `IInventoryRepository`
- `ISaleRepository`

```mermaid
classDiagram
    class VendingMachine {
        +string Id
        +string Address
    }
    class Product {
        +string Id
        +string Name
        +decimal Price
    }
    class InventoryItem {
        +string MachineId
        +string ProductId
        +int Quantity
    }
    class Sale {
        +Guid Id
        +string MachineId
        +string ProductId
        +int Quantity
        +decimal UnitPrice
        +decimal PaidAmount
        +decimal Change
        +DateTimeOffset CreatedAt
    }
    class IMachineRepository {
        <<interface>>
        +Add(VendingMachine machine)
        +GetAll()
        +GetById(string id)
    }
    class IProductRepository {
        <<interface>>
        +Add(Product product)
        +GetAll()
        +GetById(string id)
    }
    class IInventoryRepository {
        <<interface>>
        +Get(string machineId, string productId)
        +Update(InventoryItem item)
    }
    class ISaleRepository {
        <<interface>>
        +Add(Sale sale)
        +GetAll()
    }
    class MachineService
    class ProductService
    class InventoryService
    class SalesService

    MachineService --> IMachineRepository
    ProductService --> IProductRepository
    InventoryService --> IInventoryRepository
    SalesService --> IInventoryRepository
    SalesService --> ISaleRepository
    SalesService --> IProductRepository

    VendingMachine "1" --> "*" InventoryItem
    Product "1" --> "*" InventoryItem
    VendingMachine "1" --> "*" Sale
    Product "1" --> "*" Sale
```

## 5. Ключевой сценарий: продажа товара

Покупатель выбирает товар и вносит оплату. Система проверяет наличие автомата, товара и достаточного количества товара на складе, затем проверяет сумму оплаты. При успешной операции остаток уменьшается, продажа сохраняется, а покупателю возвращается сдача.

```mermaid
sequenceDiagram
    actor Buyer as Покупатель
    participant Menu as ConsoleMenu
    participant Service as SalesService
    participant Product as IProductRepository
    participant Stock as IInventoryRepository
    participant Sales as ISaleRepository

    Buyer->>Menu: Выбирает товар и вносит оплату
    Menu->>Service: Purchase(machineId, productId, payment)
    Service->>Product: GetById(productId)
    Product-->>Service: Товар и цена
    Service->>Stock: Get(machineId, productId)
    Stock-->>Service: Остаток товара

    alt Товар отсутствует
        Service-->>Menu: OutOfStockException
        Menu-->>Buyer: Товар закончился
    else Оплаты недостаточно
        Service-->>Menu: InsufficientPaymentException
        Menu-->>Buyer: Недостаточно средств
    else Покупка возможна
        Service->>Stock: Update(остаток - 1)
        Service->>Sales: Add(запись о продаже)
        Sales-->>Service: Продажа сохранена
        Service-->>Menu: Продажа и сдача
        Menu-->>Buyer: Выдача товара и сдача
    end
```

## 6. Состояния запасов

Количество товара в автомате определяет его доступность для продажи. При уменьшении остатка до нуля товар становится недоступным. После пополнения запас снова становится доступным.

```mermaid
stateDiagram-v2
    [*] --> Available: Остаток больше 0
    Available --> Available: Продажа, остаток больше 0
    Available --> OutOfStock: Продан последний товар
    OutOfStock --> Available: Пополнение запаса
    Available --> Available: Пополнение запаса
```

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
|---|---|---|---|
| Автоматы | `Dictionary<string, VendingMachine>` | Быстрый поиск по идентификатору | O(1) в среднем |
| Каталог товаров | `Dictionary<string, Product>` | Быстрый поиск товара по идентификатору | O(1) в среднем |
| Запасы | `Dictionary<(string MachineId, string ProductId), InventoryItem>` | Поиск остатка по автомату и товару | O(1) в среднем |
| Продажи | `List<Sale>` | Хранение истории продаж и формирование отчётов | O(n) для перебора |

Для хранения данных между запусками приложения в App планируется использовать JSON-файлы. В памяти данные будут представлены словарями и списком продаж.

## 8. Паттерны и принципы

| Паттерн или принцип | Где | Зачем |
|---|---|---|
| Repository | Интерфейсы `IMachineRepository`, `IProductRepository`, `IInventoryRepository`, `ISaleRepository` | Отделить бизнес-логику от способа хранения данных |
| Service Layer | `MachineService`, `ProductService`, `InventoryService`, `SalesService` | Разделить бизнес-операции по ответственности |
| Dependency Injection | Создание сервисов в точке входа App | Передавать реализацию репозиториев через конструкторы |
| Separation of Concerns | Разделение Core, App и Tests | Не смешивать бизнес-логику, интерфейс и тестирование |

## 9. Ошибки и валидация

| Ситуация | Исключение или результат | Что видит пользователь |
|---|---|---|
| Повторный идентификатор автомата | `DuplicateMachineException` | Автомат с таким ID уже существует |
| Повторный идентификатор товара | `DuplicateProductException` | Товар с таким ID уже существует |
| Цена товара меньше или равна нулю | `InvalidPriceException` | Цена должна быть положительной |
| Неизвестный автомат или товар | `EntityNotFoundException` | Объект не найден |
| Количество пополнения меньше или равно нулю | `InvalidQuantityException` | Количество должно быть положительным |
| Недостаточный остаток | `OutOfStockException` | Товар закончился |
| Недостаточная оплата | `InsufficientPaymentException` | Недостаточно средств для покупки |

Проверка данных выполняется в Core до изменения состояния системы. App перехватывает ожидаемые ошибки и выводит понятные сообщения. Некорректный пользовательский ввод не должен приводить к аварийному завершению программы.

## 10. Тестируемость

| Внешняя зависимость | Абстракция | В тестах |
|---|---|---|
| Хранение автоматов | `IMachineRepository` | `InMemoryMachineRepository` |
| Хранение товаров | `IProductRepository` | `InMemoryProductRepository` |
| Хранение запасов | `IInventoryRepository` | `InMemoryInventoryRepository` |
| Хранение продаж | `ISaleRepository` | `InMemorySaleRepository` |

**Что и как тестируем:**

- Модульные тесты проверяют бизнес-правила сервисов: уникальность идентификаторов, корректность цены, изменение остатков, оплату, сдачу и формирование отчётов.
- Сценарные тесты соответствуют Test Stories `TS-01` — `TS-13`.
- Для сценарных тестов используются атрибуты `Trait` с категорией `TestStory` и идентификатором соответствующей истории.
- Тесты используют независимые хранилища в памяти, чтобы результаты не зависели от файлов и порядка выполнения тестов.

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | Хранение данных в JSON-файлах | SQLite, CSV | Простая реализация без отдельной СУБД, данные легко просматривать |
| 2 | Разделение бизнес-логики на сервисы | Один общий класс управления | Упрощает тестирование и поддержку |
| 3 | Репозитории через интерфейсы | Прямой доступ сервисов к файлам | Позволяет использовать разные хранилища без изменения Core |
| 4 | `decimal` для денежных значений | `double`, `float` | Подходит для денежных расчётов и не использует двоичное приближение дробных значений |

## 12. Ответственный

Проект выполняется индивидуально.

| Модуль или класс | Ответственный |
|---|---|
| `VendingMachines.Core` | @zhetiii |
| `VendingMachines.App` | @zhetiii |
| `VendingMachines.Tests` | @zhetiii |
