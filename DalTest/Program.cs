using System.IO.Pipes;
using Dal;
using DalApi;
using DO;

namespace DalTest
{
    public delegate T AskFunc<T>(int code = 0);
    internal class Program
    {
        private static readonly IDal s_dal = new DalList();
        static void Main(string[] args)
        {
            try
            {
                Initialization.Initialize(s_dal);

                PrintSubMenu("Sale", s_dal.Sale, AskSale);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }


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
            }
        }
        private static void PrintSubMenu<T>( string item,ICrud<T> crud, AskFunc<T> askFunc)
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
                         Create(crud, askFunc);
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
    }
}

    
