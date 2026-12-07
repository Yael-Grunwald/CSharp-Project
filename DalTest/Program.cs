using Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

namespace DalTest;

public delegate T AskFunk<T>(int code=0);
internal class Program
{
    static void Main(string[] args)
    {
        try {
            IDal dal = new DalList();
            Initialization.Initialize(dal);
            Console.WriteLine("Customers: " + dal.Customer.ReadAll().Count);
            Console.WriteLine("Products: " + dal.Product.ReadAll().Count);
            Console.WriteLine("Sales: " + dal.Sale.ReadAll().Count);
            Console.WriteLine("Database initialized successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    private static Product AskProduct(int code = 0)
    {
        if(code == 0)
        {
            Console.WriteLine("insert code");
            code=int.Parse(Console.ReadLine());
        }
        Console.WriteLine("insert name of product");
        string name=Console.ReadLine();

        Console.WriteLine("insert category of product");
        DO.Category category = (DO.Category)Enum.Parse(typeof(DO.Category),Console.ReadLine());

        Console.WriteLine("insert price of product");
        double price=double.Parse(Console.ReadLine());

        Console.WriteLine("insert stockQuantity");
        int stockQuantity = int.Parse(Console.ReadLine());

        return new DO.Product(code, name, category, price, stockQuantity);
    }
    private static Customer AskCustomer(int id = 0)
    {
        if(id == 0)
        {
            Console.WriteLine("insert id");
            id=int.Parse(Console.ReadLine());
        }
        Console.WriteLine("insert name");
        string name= Console.ReadLine();

        Console.WriteLine("insert address");
        string address=Console.ReadLine();

        Console.WriteLine("insert phone");
        string phone=Console.ReadLine();

        return new Customer(id, name, address, phone);
    }

    private static void Create<T>(AskFunk<T> askFunk, ICrud<T> icrud)
    {
        T item = askFunk();
        icrud.Create(item);
    }
    private static void ReadAll<T>(ICrud<T> icrud)
    {
        var items = icrud.ReadAll();
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
    public static int PrintMainMenu() {
        Console.WriteLine("1. Customer");
        Console.WriteLine("2. Product");
        Console.WriteLine("3. Sale");
        Console.WriteLine("0. Exit");

        int choice;
        int.TryParse(Console.ReadLine(), out choice);
        return choice;
    }
}
