namespace PLO._3sem.lab1;

public class Menu
{
    private readonly Vend _vend;
    private readonly Inventory _inventory;
    private readonly Admin _admin = new Admin();

    public Menu(Vend vend, Inventory inventory)
    {
        _vend = vend;
        _inventory = inventory;
    }
    
    public void PrintMenu()
    {
        Console.WriteLine("\nВыбери команду:");
        Console.WriteLine("1:Посмотреть список товаров");
        Console.WriteLine("2:Пополнить счет");
        Console.WriteLine("3:Выбрать товар");
        Console.WriteLine("4:Получить сдачу");
        Console.WriteLine("5:Пополнить товар (админ)");
        Console.WriteLine("6:Забрать деньги (админ)");
        Console.WriteLine("0:Выйти из программы");
        Console.WriteLine($"Ваш баланс:{_vend.Balance}" );
        Console.Write("Введи номер команды:");
        
    }

    public void ShowMenu()
    {
        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ShowProducts();
                    break;
                case "2":
                    Deposit();
                    break;
                case "3":
                    Buy();
                    break;
                case "4":
                    GetChange();
                    break;
                case "5":
                    RefillProduct();
                    break;
                case "6":
                    CollectMoney();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверная команда.");
                    break;
            }
            {
                
            }
        }
    } 
    private void ShowProducts()
    {
        var products = _inventory.GetProducts();

        if (products.Count == 0)
        {
            Console.WriteLine("Товары отсутствуют");
            return;
        }

        Console.WriteLine("\nДоступные товары:");
        foreach (var p in products)
        {
            Console.WriteLine(p);
        }
    }
    private void Deposit()
    {
        Console.Write("Введите номинал монеты (50, 100, 200, 500, 1000, 5000): ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value > 0)
        {
            try
            {
                var coin = new Coin(value);
                _vend.Deposit(coin);

                Console.WriteLine($"Внесено: {value} рублей");
                Console.WriteLine($"Текущий баланс: {_vend.Balance} рублей");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
        }
        else
        {
            Console.WriteLine("Некорректный номинал монеты");
        }
    }
    private void Buy()
    {
        Console.Write("Введите ID товара: ");
        string? id = Console.ReadLine();

        try
        {
            var product = _inventory.GetProduct(id);

            bool hasBuy = _vend.BuyProduct(product);

            if (hasBuy)
            {
                Console.WriteLine($"Вы купили {product.Name} за {product.Price} рублей");
                Console.WriteLine($"Остаток на балансе: {_vend.Balance} рублей");
            }
            else
            {
                Console.WriteLine($"Упс! {product.Name} застрял");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }
    }
    private void GetChange()
    {
        var coins = _vend.GiveChange();

        if (coins.Count == 0)
        {
            Console.WriteLine("Сдачи нет");
        }
        else
        {
            Console.WriteLine("Ваша сдача:");
            foreach (var coin in coins)
                Console.WriteLine($"{coin.Value} рублей");
        }
    }
    private void RefillProduct()
    {
        Console.Write("Введите ID товара: ");
        string? id = Console.ReadLine();

        Console.Write("Введите количество для пополнения: ");
        string? qtyInput = Console.ReadLine();

        if (int.TryParse(qtyInput, out int qty) && qty > 0)
        {
            try
            {
                _admin.RefillProduct(_inventory, id!, qty);
                Console.WriteLine($"Товар с ID {id} пополнен на {qty} шт.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
        else
        {
            Console.WriteLine("Некорректное количество");
        }
    }
    
    private void CollectMoney()
    {
        int collected = _admin.CollectMoney(_vend);
        Console.WriteLine($"Вы забрали {collected} рублей из автомата");
    }
    
    
}