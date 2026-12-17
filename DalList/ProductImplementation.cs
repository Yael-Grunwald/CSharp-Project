
using DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal;

internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start creating product");

        if (DataSource.Products.Any(p => p?.Id == item.Id))
        {
            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Product already exists");

            throw new DalAlreadyExistsException("Product already exists");
        }

        DataSource.Products.Add(item);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Product created successfully");

        return item.Id;
    }

    public Product? Read(int id)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading product");

        Product? product = DataSource.Products
            .FirstOrDefault(p => p?.Id == id);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            product != null ? "Product read successfully" : "Product not found");

        return product;
    }

    public List<Product?> ReadAll(Func<Product, bool>? filter = null)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading all products");

        List<Product?> products;

        if (filter == null)
        {
            products = DataSource.Products
                .Where(p => p != null)
                .Select(p => p!)
                .ToList();
        }
        else
        {
            products = DataSource.Products
                .Where(p => p != null && filter(p))
                .Select(p => p!)
                .ToList();
        }

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            $"ReadAll completed successfully. Found {products.Count} products");

        return products;
    }

    public void Update(Product item)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start updating product");

        int index = DataSource.Products
            .Select((product, index) => new { product, index })
            .Where(x => x.product?.Id == item.Id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
        {
            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Product does not exist");

            throw new DalDoesNotExistException("Product does not exist");
        }

        DataSource.Products[index] = item;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Product updated successfully");
    }

    public void Delete(int id)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start deleting product");

        int index = DataSource.Products
            .Select((product, index) => new { product, index })
            .Where(x => x.product?.Id == id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
        {
            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Product does not exist");

            throw new DalDoesNotExistException("Product does not exist");
        }

        DataSource.Products.RemoveAt(index);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Product deleted successfully");
    }

    public Product? Read(Func<Product, bool> filter)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading product by filter");

        Product? product = DataSource.Products
            .FirstOrDefault(p => p != null && filter(p));

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            product != null ? "Product read successfully" : "Product not found");

        return product;
    }
}
