namespace Dal;
using DO;

internal static class DataSource
{
    internal static List<DO.Product?> Products = new();
    internal static List<DO.Customer?> Customers = new();
    internal static List<DO.Sale?> Sales = new();

    internal static class Config
    {
        // SALE
        internal const int StartSaleId = 100;
        private static int nextSaleId = StartSaleId;
        internal static int NextSaleId => nextSaleId++;
        // PRODACT
        internal const int StartProductId = 1;
        private static int nextProductId = StartProductId;
        internal static int NextProductId => nextProductId++;
    }
}
