using DalApi;
using DO;

namespace DalTest;

public static class Initialization
{
    private static IDal s_dal = null!;
    public static void Initialize(IDal dal)
    {
        s_dal = dal;
        createCustomers();
        createProducts();
        createSales();
    }
    private static void createCustomers()
    {
        s_dal.Customer.Create(new Customer(
            1, "David", "Jerusalem", "0501234567"));

        s_dal.Customer.Create(new Customer(
            2, "Moshe", "Bnei Brak", "0521234567"));

        s_dal.Customer.Create(new Customer(
            3, "Yosef", "Ashdod", "0541234567"));
    }
    private static void createProducts()
    {
        s_dal.Product.Create(new Product(
            1, "Gold Earrings", Category.Earrings, 120, 10));

        s_dal.Product.Create(new Product(
            2, "Silver Necklace", Category.Necklaces, 180, 8));

        s_dal.Product.Create(new Product(
            3, "Gold Bracelet", Category.Bracelets, 250, 5));

        s_dal.Product.Create(new Product(
            4, "Diamond Ring", Category.Rings, 500, 3));

        s_dal.Product.Create(new Product(
            5, "Classic Watch", Category.Watches, 350, 7));
    }
    private static void createSales()
    {
        s_dal.Sale.Create(new Sale(
            100, 1, 2, 200, false,
            new DateTime(2026, 1, 1),
            new DateTime(2026, 12, 31)));

        s_dal.Sale.Create(new Sale(
            101, 2, 3, 300, true,
            new DateTime(2026, 1, 1),
            new DateTime(2026, 12, 31)));
    }


}
