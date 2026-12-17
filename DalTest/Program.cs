
using Dal;
using DalApi;
using DO;
using System.Reflection;
using Tools;

namespace DalTest;

public delegate T AskFunc<T>(int code = 0);

internal class Program
{
    private static readonly IDal s_dal = new DalList();
    static void Main(string[] args)
    {
        try
        {
            Initialization.Initialize(s_dal);

            int choice = PrintMainMenu();

            while (choice != 0)
            {
                switch (choice)
                {
                    case 1:
                        PrintSubMenu("Customer", s_dal.Customer, AskCustomer);
                        break;

                    case 2:
                        PrintSubMenu("Product", s_dal.Product, AskProduct);
                        break;

                    case 3:
                        PrintSubMenu("Sale", s_dal.Sale, AskSale);
                        break;
                    case 4:
                        LogManager.CleanLog();
                        Console.WriteLine("Log cleaned successfully");
                        break;
                }

                choice = PrintMainMenu();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            var method = MethodBase.GetCurrentMethod()!;

            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                ex.Message);
        }
    }

    private static Product AskProduct(int code = 0)
    {
        if (code == 0)
        {
            Console.WriteLine("insert code");
            int.TryParse(Console.ReadLine(), out code);
        }

        Console.WriteLine("insert name of product");
        string name = Console.ReadLine();

        Console.WriteLine("insert category of product");
        DO.Category category =
            (DO.Category)Enum.Parse(typeof(DO.Category), Console.ReadLine());

        Console.WriteLine("insert price of product");
        double.TryParse(Console.ReadLine(), out double price);

        Console.WriteLine("insert stockQuantity");
        int.TryParse(Console.ReadLine(), out int stockQuantity);

        return new DO.Product(code, name, category, price, stockQuantity);
    }

    private static Customer AskCustomer(int id = 0)
    {
        if (id == 0)
        {
            Console.WriteLine("insert id");
            int.TryParse(Console.ReadLine(), out id);
        }

        Console.WriteLine("insert name");
        string name = Console.ReadLine();

        Console.WriteLine("insert address");
        string address = Console.ReadLine();

        Console.WriteLine("insert phone");
        string phone = Console.ReadLine();

        return new Customer(id, name, address, phone);
    }

    private static Sale AskSale(int code = 0)
    {
        Console.WriteLine("Enter Product ID:");
        int.TryParse(Console.ReadLine(), out int productId);

        Console.WriteLine("Enter Required Quantity:");
        int.TryParse(Console.ReadLine(), out int quantity);

        Console.WriteLine("Enter Promotion Price:");
        double.TryParse(Console.ReadLine(), out double price);

        Console.WriteLine("Is this promotion for club members only? (true/false)");
        bool.TryParse(Console.ReadLine(), out bool clubMembersOnly);

        Console.WriteLine("Enter Start Date:");
        DateTime.TryParse(Console.ReadLine(), out DateTime startDate);

        Console.WriteLine("Enter End Date:");
        DateTime.TryParse(Console.ReadLine(), out DateTime endDate);

        return new Sale(code, productId, quantity, price,
                        clubMembersOnly, startDate, endDate);
    }

    private static void Create<T>(AskFunc<T> askFunc, ICrud<T> icrud)
    {
        T item = askFunc();
        icrud.Create(item);
    }

    private static void Read<T>(ICrud<T> crud)
    {
        try
        {
            Console.WriteLine("Enter Code");
            int.TryParse(Console.ReadLine(), out int code);

            Console.WriteLine(crud.Read(code));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            var method = MethodBase.GetCurrentMethod()!;

            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                e.Message);

        }
    }

    private static void ReadAll<T>(ICrud<T> icrud)
    {
        var items = icrud.ReadAll();

        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }

    private static void Update<T>(ICrud<T> crud, AskFunc<T> askFunc)
    {
        try
        {
            Console.WriteLine("Enter Code");
            int.TryParse(Console.ReadLine(), out int code);

            T item = askFunc(code);
            crud.Update(item);

            Console.WriteLine("Updated successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            var method = MethodBase.GetCurrentMethod()!;

            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                e.Message);
        }
    }

    private static void Delete<T>(ICrud<T> crud)
    {
        try
        {
            Console.WriteLine("Enter Code");
            int.TryParse(Console.ReadLine(), out int code);

            crud.Delete(code);

            Console.WriteLine("Deleted successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            var method = MethodBase.GetCurrentMethod()!;

            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                e.Message);
        }
    }

    private static void PrintSubMenu<T>(
        string item,
        ICrud<T> crud,
        AskFunc<T> askFunc)
    {
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine($"\n--- {item} Menu ---");
            Console.WriteLine("0. Back");
            Console.WriteLine("1. Create");
            Console.WriteLine("2. Read");
            Console.WriteLine("3. Read All");
            Console.WriteLine("4. Update");
            Console.WriteLine("5. Delete");

            int.TryParse(Console.ReadLine(), out choice);

            switch (choice)
            {
                case 0:
                    break;

                case 1:
                    Create(askFunc, crud);
                    break;

                case 2:
                    Read(crud);
                    break;

                case 3:
                    ReadAll(crud);
                    break;

                case 4:
                    Update(crud, askFunc);
                    break;

                case 5:
                    Delete(crud);
                    break;
            }
        }
    }

    public static int PrintMainMenu()
    {
        Console.WriteLine("1. Customer");
        Console.WriteLine("2. Product");
        Console.WriteLine("3. Sale");
        Console.WriteLine("4. Clean Log");
        Console.WriteLine("0. Exit");


        int.TryParse(Console.ReadLine(), out int choice);
        return choice;
    }
}