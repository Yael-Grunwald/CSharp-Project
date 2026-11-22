
using DalApi;
using DO;

namespace Dal;

internal class SaleImplementation : ISale
{
    public int Create(Sale item)
    {
        if (DataSource.Sales.Any(s => s?.Id == item.Id))
            throw new Exception("Sale already exists");

        DataSource.Sales.Add(item);
        return item.Id;
    }

    public Sale? Read(int id)
    {
        return DataSource.Sales.FirstOrDefault(s => s?.Id == id);
    }

    public List<Sale> ReadAll()
    {
        return DataSource.Sales
            .Where(s => s != null)
            .Select(s => s!)
            .ToList();
    }

    public void Update(Sale item)
    {
        int index = DataSource.Sales.FindIndex(s => s?.Id == item.Id);

        if (index == -1)
            throw new Exception("Sale does not exist");

        DataSource.Sales[index] = item;
    }

    public void Delete(int id)
    {
        int index = DataSource.Sales.FindIndex(s => s?.Id == id);

        if (index == -1)
            throw new Exception("Sale does not exist");

        DataSource.Sales.RemoveAt(index);
    }
}
