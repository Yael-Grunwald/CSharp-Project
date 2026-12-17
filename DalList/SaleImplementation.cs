
using DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal;

internal class SaleImplementation : ISale
{
    public int Create(Sale item)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start creating sale");

        if (DataSource.Sales.Any(s => s?.Id == item.Id))
        {
            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Sale already exists");

            throw new DalAlreadyExistsException("Sale already exists");
        }

        DataSource.Sales.Add(item);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Sale created successfully");

        return item.Id;
    }

    public Sale? Read(int id)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading sale");

        Sale? sale = DataSource.Sales
            .FirstOrDefault(s => s?.Id == id);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            sale != null ? "Sale read successfully" : "Sale not found");

        return sale;
    }

    public List<Sale?> ReadAll(Func<Sale, bool>? filter = null)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading all sales");

        List<Sale?> sales;

        if (filter == null)
        {
            sales = DataSource.Sales
                .Where(s => s != null)
                .Select(s => s!)
                .ToList();
        }
        else
        {
            sales = DataSource.Sales
                .Where(s => s != null && filter(s))
                .Select(s => s!)
                .ToList();
        }

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            $"ReadAll completed successfully. Found {sales.Count} sales");

        return sales;
    }

    public void Update(Sale item)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start updating sale");

        int index = DataSource.Sales
            .Select((sale, index) => new { sale, index })
            .Where(x => x.sale?.Id == item.Id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
        {
            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Sale does not exist");

            throw new DalDoesNotExistException("Sale does not exist");
        }

        DataSource.Sales[index] = item;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Sale updated successfully");
    }

    public void Delete(int id)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start deleting sale");

        int index = DataSource.Sales
            .Select((sale, index) => new { sale, index })
            .Where(x => x.sale?.Id == id)
            .Select(x => x.index)
            .FirstOrDefault(-1);

        if (index == -1)
        {
            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Sale does not exist");

            throw new DalDoesNotExistException("Sale does not exist");
        }

        DataSource.Sales.RemoveAt(index);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Sale deleted successfully");
    }

    public Sale? Read(Func<Sale, bool> filter)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading sale by filter");

        Sale? sale = DataSource.Sales
            .FirstOrDefault(s => s != null && filter(s));

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            sale != null ? "Sale read successfully" : "Sale not found");

        return sale;
    }
}
