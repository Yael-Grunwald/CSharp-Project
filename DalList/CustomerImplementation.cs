using DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal;

internal class CustomerImplementation : ICustomer
{
    public int Create(Customer item)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start creating customer");

        if (DataSource.Customers.Any(c => c?.Id == item.Id))
        {
            LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Customer already exists");
            throw new DalAlreadyExistsException("Customer already exists");

        }
        
        DataSource.Customers.Add(item);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Customer created successfully");

        return item.Id;
    }

    public Customer? Read(int id)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading customer");

        Customer? customer = DataSource.Customers
            .FirstOrDefault(c => c?.Id == id);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            customer != null ? "Customer read successfully" : "Customer not found");

        return customer;
    }

    public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading all customers");

        List<Customer?> customers;

        if (filter == null)
        {
            customers = DataSource.Customers
                .Where(c => c != null)
                .Select(c => c!)
                .ToList();
        }
        else
        {
            customers = DataSource.Customers
                .Where(c => c != null && filter(c))
                .Select(c => c!)
                .ToList();
        }

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            $"ReadAll completed successfully. Found {customers.Count} customers");

        return customers;
    }

    public void Update(Customer item)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start updating customer");

        int index = DataSource.Customers
        .Select((customer, index) => new { customer, index })
        .Where(x => x.customer?.Id == item.Id)
        .Select(x => x.index)
        .FirstOrDefault(-1);
        if (index == -1)
        {
            LogManager.WriteToLog(
         method.DeclaringType!.FullName!,
         method.Name,
         "Customer does not exist");
            throw new DalDoesNotExistException("Customer does not exist");

        }
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Customer Updated successfully");
        DataSource.Customers[index] = item;
    }

    public void Delete(int id)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start deleting customer");

        int index = DataSource.Customers
        .Select((customer, index) => new { customer, index })
        .Where(x => x.customer?.Id == id)
        .Select(x => x.index)
        .FirstOrDefault(-1);

        if (index == -1)
        {

            LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Customer does not exist");
            throw new DalDoesNotExistException("Customer does not exist");

        }
        LogManager.WriteToLog(
       method.DeclaringType!.FullName!,
       method.Name,
       "Customer Deleted successfully");
        DataSource.Customers.RemoveAt(index);
    }
    public Customer? Read(Func<Customer, bool> filter)
    {
        var method = MethodBase.GetCurrentMethod()!;

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Start reading customer by filter");

        Customer? customer = DataSource.Customers
            .FirstOrDefault(c => c != null && filter(c));

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            customer != null ? "Customer read successfully" : "Customer not found");

        return customer;
    }


}
