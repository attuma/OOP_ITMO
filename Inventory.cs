namespace PLO._3sem.lab1;

public class Inventory
{
    private readonly Dictionary<string, Product> _products = new();

    public void AddProduct(Product product)
    {
        if (_products.ContainsKey(product.ID))
        {
            throw new InvalidOperationException("Такой товар уже существует");
        }
        _products[product.ID] =  product;
    }

    public void RemoveProduct(string id)
    {
        if (!_products.Remove(id))
        {
            throw new InvalidOperationException("Такого товара нет");
        }
    }

    public Product GetProduct(string id)
    {
        if (!_products.ContainsKey(id))
        {
            throw new InvalidOperationException("Товар не найден");
        }

        return _products[id];
    }

    public void Refill(string id, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException("Добавляемое количество меньше нуля!!");
        }
        Product product = GetProduct(id);
        product.Quantity += quantity;
    }

    public IReadOnlyCollection<Product> GetProducts()
    {
        return _products.Values.ToList();
    }
}