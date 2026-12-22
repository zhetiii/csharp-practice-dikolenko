# Архитектура: Сеть торговых автоматов

## 1. Обзор

Приложение «Сеть торговых автоматов» — консольная система для управления торговыми автоматами, каталогом товаров, запасами и продажами.

Система позволяет:
- регистрировать торговые автоматы;
- добавлять товары в каталог;
- задавать начальные остатки товаров в автоматах;
- просматривать остатки;
- проводить продажи с расчётом сдачи;
- пополнять запасы;
- просматривать отчёт о продажах.

Архитектура разделена на три проекта:
- `VendingMachines.Core` — сущности и бизнес-логика;
- `VendingMachines.App` — консольный интерфейс;
- `VendingMachines.Tests` — автоматизированные тесты.

Данные хранятся в оперативной памяти в коллекциях `List<T>`. Постоянное хранение между запусками приложения не реализовано: после завершения программы данные сбрасываются.

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `VendingMachines.Core` | Class Library | Сущности предметной области и сервисы с бизнес-правилами | — |
| `VendingMachines.App` | Console Application | Консольное меню, ввод и вывод данных, вызов сервисов Core | `Core` |
| `VendingMachines.Tests` | xUnit | Модульные и сценарные тесты бизнес-логики | `Core` |

**Правило зависимостей:** Core не зависит от консольного приложения и пользовательского интерфейса. App использует сервисы Core. Tests проверяет Core независимо от App.

## 3. Компоненты системы

Основные компоненты приложения:

- `Program` — точка входа, создание сервисов и отображение главного меню.
- Методы консольного приложения — обработка действий пользователя и вызов соответствующих сервисов.
- Сервисы Core — выполнение бизнес-операций.
- Сущности Core — представление данных предметной области.
- Tests — проверка поведения сервисов и бизнес-правил.

```mermaid
flowchart TD
    User(["Пользователь"])

    subgraph App["VendingMachines.App"]
        Program["Program — точка входа"]
        Menu["Консольное меню"]
        Input["Ввод и вывод данных"]
    end

    subgraph Core["VendingMachines.Core"]
        MachineService["MachineService"]
        ProductService["ProductService"]
        InventoryService["InventoryService"]
        SalesService["SalesService"]
        Entities["Сущности предметной области"]
    end

    Tests["VendingMachines.Tests"]

    User --> Program
    Program --> Menu
    Menu --> Input

    Input --> MachineService
    Input --> ProductService
    Input --> InventoryService
    Input --> SalesService

    MachineService --> Entities
    ProductService --> Entities
    InventoryService --> Entities
    SalesService --> Entities

    Tests --> Core
```

## 4. Модель предметной области

### 4.1. Сущности

| Сущность | Назначение | Основные свойства |
|---|---|---|
| `VendingMachine` | Торговый автомат | `Id`, `Address` |
| `Product` | Товар каталога | `Id`, `Name`, `Price` |
| `InventoryItem` | Остаток товара в конкретном автомате | `VendingMachineId`, `ProductId`, `Quantity` |
| `Sale` | Запись о продаже | `Id`, `VendingMachineId`, `ProductId`, `Quantity`, `PaidAmount`, `Change`, `SaleDate` |
| `SalesReport` | Отчёт по продажам | `Sales`, `TotalAmount` |

Свойства сущностей задаются при создании объектов. Проверки корректности основных данных выполняются в конструкторах сущностей и сервисах.

### 4.2. Сервисы

| Сервис | Ответственность |
|---|---|
| `MachineService` | Добавление торговых автоматов и получение списка автоматов |
| `ProductService` | Добавление товаров и получение списка каталога |
| `InventoryService` | Установка начального остатка, просмотр запасов и пополнение существующих запасов |
| `SalesService` | Проведение продаж, получение истории продаж и формирование отчёта |

### 4.3. Связи между компонентами

`InventoryService` использует `MachineService` и `ProductService`, чтобы проверять существование автомата и товара.

`SalesService` использует `ProductService` и `InventoryService`, чтобы проверить товар, наличие запаса и выполнить продажу.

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
        +string VendingMachineId
        +string ProductId
        +int Quantity
    }

    class Sale {
        +string Id
        +string VendingMachineId
        +string ProductId
        +int Quantity
        +decimal PaidAmount
        +decimal Change
        +DateTime SaleDate
    }

    class SalesReport {
        +IReadOnlyList~Sale~ Sales
        +decimal TotalAmount
    }

    class MachineService {
        -List machines
        +AddMachine(id, address)
        +GetAllMachines()
    }

    class ProductService {
        -List products
        +AddProduct(id, name, price)
        +GetAllProducts()
    }

    class InventoryService {
        -List inventory
        -MachineService machineService
        -ProductService productService
        +SetStock(machineId, productId, quantity)
        +RefillStock(machineId, productId, quantity)
        +GetStock(machineId)
    }

    class SalesService {
        -ProductService productService
        -InventoryService inventoryService
        -List sales
        +Purchase(machineId, productId, paidAmount)
        +GetAllSales()
        +GetSalesReport()
    }

    InventoryService --> MachineService
    InventoryService --> ProductService
    SalesService --> ProductService
    SalesService --> InventoryService

    MachineService ..> VendingMachine
    ProductService ..> Product
    InventoryService ..> InventoryItem
    SalesService ..> Sale
    SalesService ..> SalesReport
```

## 5. Ключевой сценарий: продажа товара

Покупатель выбирает автомат и товар, затем вносит оплату. Система проверяет корректность операции. Если покупка возможна, остаток уменьшается на одну единицу, создаётся запись о продаже и рассчитывается сдача.

Последовательность действий:

1. Консольное приложение получает идентификатор автомата, товара и сумму оплаты.
2. `SalesService` проверяет сумму оплаты.
3. `SalesService` проверяет существование товара через `ProductService`.
4. `SalesService` получает остаток через `InventoryService`.
5. Проверяется наличие товара и достаточность оплаты.
6. `SalesService` создаёт объект `Sale` с рассчитанной сдачей.
7. `InventoryService` обновляет остаток, уменьшая его на одну единицу.
8. `SalesService` добавляет запись о продаже в свою коллекцию.
9. Приложение выводит информацию о продаже и сдаче.

```mermaid
sequenceDiagram
    actor Buyer as Покупатель
    participant App as VendingMachines.App
    participant Sales as SalesService
    participant Products as ProductService
    participant Inventory as InventoryService

    Buyer->>App: Выбирает автомат и товар, вносит оплату
    App->>Sales: Purchase(machineId, productId, paidAmount)

    Sales->>Products: Проверка существования товара
    Products-->>Sales: Список товаров

    Sales->>Inventory: GetStock(machineId)
    Inventory-->>Sales: Остатки товаров

    alt Автомат или товар не существует
        Sales-->>App: Ошибка операции
        App-->>Buyer: Сообщение об ошибке
    else Товара нет в наличии
        Sales-->>App: Ошибка отсутствия товара
        App-->>Buyer: Товар закончился
    else Оплаты недостаточно
        Sales-->>App: Ошибка недостаточной оплаты
        App-->>Buyer: Недостаточно средств
    else Покупка возможна
         Sales->>Sales: Создание объекта Sale
         Sales->>Inventory: SetStock(machineId, productId, quantity - 1)
         Sales->>Sales: Добавление записи о продаже
         Sales-->>App: Продажа и рассчитанная сдача
        App-->>Buyer: Результат покупки
    end
```

## 6. Состояния запасов

Количество товара в автомате определяет возможность его продажи.

- Если количество больше нуля, товар доступен.
- При успешной продаже количество уменьшается на единицу.
- Если количество становится равным нулю, товар становится недоступен.
- При пополнении существующего запаса количество увеличивается.

```mermaid
stateDiagram-v2
    [*] --> Available: Начальный остаток больше 0
    [*] --> OutOfStock: Начальный остаток равен 0

    Available --> Available: Продажа, остаток больше 0
    Available --> OutOfStock: Продан последний товар

    OutOfStock --> Available: Пополнение запаса
    Available --> Available: Пополнение запаса
```

## 7. Структуры данных и алгоритмы

Для хранения данных используются стандартные коллекции .NET.

| Данные | Структура | Назначение |
|---|---|---|
| Торговые автоматы | `List<VendingMachine>` | Хранение зарегистрированных автоматов |
| Каталог товаров | `List<Product>` | Хранение товаров |
| Остатки | `List<InventoryItem>` | Хранение количества товаров по автоматам |
| Продажи | `List<Sale>` | Хранение истории продаж |

Для поиска объектов используются операции перебора коллекций, например `Any`, `FirstOrDefault` и LINQ-фильтрация.

Основные операции поиска по списку имеют линейную сложность `O(n)`. Формирование отчёта также требует перебора записей о продажах.

Все коллекции находятся в памяти приложения. Отдельная база данных, файлы JSON и постоянное хранилище в текущей версии не используются.

## 8. Паттерны и принципы

| Принцип или подход | Где применяется | Назначение |
|---|---|---|
| Service Layer | `MachineService`, `ProductService`, `InventoryService`, `SalesService` | Разделение бизнес-операций по ответственности |
| Separation of Concerns | Разделение Core, App и Tests | Отделение бизнес-логики от интерфейса и тестирования |
| Constructor Injection | Конструктор `InventoryService` и `SalesService` | Передача необходимых сервисов через конструктор |
| Инкапсуляция | Сущности и сервисы | Контроль доступа к данным и проверка операций |

Сервисы создаются в точке входа приложения `Program`. Для передачи зависимостей используется конструкторная передача объектов сервисов. Отдельный DI-контейнер и интерфейсы репозиториев не применяются.

## 9. Ошибки и валидация

Проверки выполняются в Core до изменения состояния приложения.

| Ситуация | Поведение системы |
|---|---|
| Повторный идентификатор автомата | `MachineService` отклоняет добавление |
| Повторный идентификатор товара | `ProductService` отклоняет добавление |
| Пустой идентификатор или название | Конструктор сущности отклоняет некорректные данные |
| Цена меньше или равна нулю | Конструктор `Product` отклоняет товар |
| Неизвестный автомат | `InventoryService` или `SalesService` отклоняет операцию |
| Неизвестный товар | `ProductService` или `SalesService` отклоняет операцию |
| Нулевое или отрицательное количество пополнения | `InventoryService` отклоняет пополнение |
| Отсутствие товара в запасе | Продажа не выполняется |
| Недостаточная оплата | Продажа не выполняется |
| Недопустимая сумма оплаты | Продажа не выполняется |

Для обработки ошибочных операций используются стандартные исключения .NET:
- `ArgumentException` — некорректные строковые аргументы;
- `ArgumentOutOfRangeException` — недопустимые значения количества, цены или суммы;
- `ArgumentNullException` — отсутствие обязательной зависимости;
- `InvalidOperationException` — невозможность выполнить операцию в текущем состоянии;
- `KeyNotFoundException` — отсутствие автомата или товара.

Консольное приложение перехватывает ожидаемые ошибки и выводит пользователю сообщения.

## 10. Тестируемость

Тесты расположены в проекте `VendingMachines.Tests` и проверяют бизнес-логику `VendingMachines.Core`.

В тестах сервисы создаются с необходимыми зависимостями. Данные хранятся в новых экземплярах сервисов и коллекций, поэтому тесты не зависят от файлового хранилища или базы данных.

Проверяются следующие сценарии:

- добавление автоматов и товаров;
- отклонение повторных идентификаторов;
- проверка корректности цены;
- установка и просмотр остатков;
- пополнение запасов;
- успешная и неуспешная продажа;
- уменьшение остатка после продажи;
- расчёт сдачи;
- формирование отчёта по продажам;
- отчёт при отсутствии продаж.

Для сценарных тестов используются атрибуты `Trait` с идентификаторами User Stories и Test Stories.

## 11. Решения и компромиссы

| Решение | Причина | Ограничение |
|---|---|---|
| Разделение логики на сервисы | Упрощает поддержку и тестирование | Для небольшой системы создаёт несколько отдельных классов |
| Использование `List<T>` | Простая структура для хранения коллекций | Поиск выполняется линейным перебором |
| Хранение данных в памяти | Не требует настройки базы данных или файлов | После завершения приложения данные теряются |
| Тип `decimal` для денежных значений | Подходит для денежных расчётов | Требует корректного ввода и проверки сумм |
| Передача зависимостей через конструкторы | Делает связи сервисов явными | Отдельный контейнер внедрения зависимостей не используется |

## 12. Ответственный

Проект выполняется индивидуально.

| Модуль или класс | Ответственный |
|---|---|
| `VendingMachines.Core` | @zhetiii |
| `VendingMachines.App` | @zhetiii |
| `VendingMachines.Tests` | @zhetiii |