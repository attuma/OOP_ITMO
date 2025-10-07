namespace PLO._3sem.lab1;

public class Vend
{
    private int _balance;
    private int _bank; 
    private static readonly Random Chance = new Random();

    public int Balance => _balance;

    public void Deposit(Coin coin)
    {
        _balance += coin.Value;
    }

    public bool BuyProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (product.Quantity <= 0)
        {
            throw new InvalidOperationException("Товар закончился");
        }

        if (_balance < product.Price)
        {
            throw new InvalidOperationException("Недостаточно средств");
        }

        _balance -= product.Price;
        _bank += product.Price;
        
        double chance = Chance.NextDouble();
        if (chance <= 0.98)
        {
            product.Quantity -= 1;
            return true; 
        }
        else
        {
            return false; 
        }
    } 
    public List<Coin> GiveChange()
    {
        var change = new List<Coin>();
        if (_balance == 0)
            return change;

        int remaining = _balance;
        int[] denominations = { 5000, 1000, 500, 200, 100, 50 };

        foreach (int value in denominations)
        {
            while (remaining >= value)
            {
                change.Add(new Coin(value));
                remaining -= value;
            }
        }

        _balance = 0;
        return change;
    }
    public int CollectBank()
    {
        int collected = _bank;
        _bank = 0;
        return collected;
    }

}
    
    
