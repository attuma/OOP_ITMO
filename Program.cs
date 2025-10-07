namespace PLO._3sem.lab1;

public class Program
{
    public static void Main()
    {
        var inventory = new Inventory();
        inventory.AddProduct(new Product("PEPSI", 150, 3));    
        inventory.AddProduct(new Product("SNICKERS", 100, 5));
        inventory.AddProduct(new Product("WATER", 50, 10));
        
        var vend = new Vend();
        var menu = new Menu(vend, inventory);
        
        menu.ShowMenu();

    }
}