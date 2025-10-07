namespace PLO._3sem.lab1;

public class Coin
{
    private static readonly int[] ValidValues = { 50, 100, 200, 500, 1000, 5000 };
    public int Value { get; }

    public Coin(int value)
    {
        if (ValidValues.Contains(value))
        {
            Value = value;
            
        }
        else
        {
            throw new ArgumentException("Автомат не может принят эту купюру");
        }
        
    }
}