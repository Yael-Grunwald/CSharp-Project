using Dal;
using DalApi;

namespace DalTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDal dal = new DalList();

            Initialization.Initialize(dal);
            Console.WriteLine("Customers: " + dal.Customer.ReadAll().Count);
            Console.WriteLine("Products: " + dal.Product.ReadAll().Count);
            Console.WriteLine("Sales: " + dal.Sale.ReadAll().Count);

            Console.WriteLine("Database initialized successfully!");
        }
    }
}