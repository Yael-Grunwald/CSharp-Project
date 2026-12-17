
using DalApi;
using DO;

namespace Dal;
internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        if (DataSource.Products.Any(p => p?.Id == item.Id))
            throw new DalAlreadyExistsException("Product already exists");

        DataSource.Products.Add(item);
        return item.Id;
    }

    public Product? Read(int id)
    {
        return DataSource.Products.FirstOrDefault(p => p?.Id == id);
    }

    public List<Product?> ReadAll(Func<Product, bool>? filter = null)
    {
        if (filter == null)
        {
            return DataSource.Products
                .Where(p => p != null)
                .Select(p => p!)
                .ToList();
        }
        else
            return DataSource.Products
                .Where(p => p != null && filter(p))
                .Select(p => p!)
                .ToList();
    }

    public void Update(Product item)
    {
        int index = DataSource.Products
            .Select((product, index) => new { product, index })
            .Where(x => x.product?.Id == item.Id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
            throw new DalDoesNotExistException("Product does not exist");

        DataSource.Products[index] = item;
    }

    public void Delete(int id)
    {
        int index = DataSource.Products
            .Select((product, index) => new { product, index })
            .Where(x => x.product?.Id == id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
            throw new DalDoesNotExistException("Product does not exist");

        DataSource.Products.RemoveAt(index);
    }

    public Product? Read(Func<Product, bool> filter)
    {
        return DataSource.Products
            .FirstOrDefault(p => p != null && filter(p));
    }
}

