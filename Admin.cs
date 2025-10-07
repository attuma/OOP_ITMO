namespace PLO._3sem.lab1;

public class Admin
{
    
    public void RefillProduct(Inventory inventory, string id, int quantity)
    {
        inventory.Refill(id, quantity);
    }

    
    public int CollectMoney(Vend vend)
    {
        return vend.CollectBank();
    }
}
