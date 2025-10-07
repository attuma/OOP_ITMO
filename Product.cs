namespace PLO._3sem.lab1;

public class Product
{
    private static int _counter = 0;  
    public string  ID { get; }
    public string Name { get; }
    public int Price { get; }
    public int Quantity { get; set; }

    public Product(string name, int price, int quantity)
    {
        Name = name;
        Quantity = quantity;
        _counter++;
        if (_counter < 1000)
        {
            ID = _counter.ToString("D3");
        }
        else
        {
            throw new InvalidOperationException("Автомат переполнен");
        }
        
        if (price % 50 == 0)
        {
            Price = price;
        }
        else
        {
            throw new ArgumentException("некоректная цена, невозможно выдать сдачу");
        }
    }

    public override string ToString() => $"#{ID}: {Name} [{Price}] x{Quantity}";
    
}