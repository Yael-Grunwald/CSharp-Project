
using DalApi;
using DO;

namespace Dal;

internal class SaleImplementation : ISale
{
    public int Create(Sale item)
    {
        if (DataSource.Sales.Any(s => s?.Id == item.Id))
            throw new DalAlreadyExistsException("Sale already exists");

        DataSource.Sales.Add(item);
        return item.Id;
    }

    public Sale? Read(int id)
    {
        return DataSource.Sales.FirstOrDefault(s => s?.Id == id);
    }

    public List<Sale?> ReadAll(Func<Sale, bool>? filter = null)
    {
        if (filter == null)
        {
            return DataSource.Sales
                .Where(s => s != null)
                .Select(s => s!)
                .ToList();
        }
        else
            return DataSource.Sales
                .Where(s => s != null && filter(s))
                .Select(s => s!)
                .ToList();
    }

    public void Update(Sale item)
    {
        int index = DataSource.Sales
            .Select((sale, index) => new { sale, index })
            .Where(x => x.sale?.Id == item.Id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
            throw new DalDoesNotExistException("Sale does not exist");

        DataSource.Sales[index] = item;
    }

    public void Delete(int id)
    {
        int index = DataSource.Sales
            .Select((sale, index) => new { sale, index })
            .Where(x => x.sale?.Id == id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
            throw new DalDoesNotExistException("Sale does not exist");

        DataSource.Sales.RemoveAt(index);
    }

    public Sale? Read(Func<Sale, bool> filter)
    {
        return DataSource.Sales
            .FirstOrDefault(s => s != null && filter(s));
    }
}
