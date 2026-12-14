using DalApi;
using DO;

namespace Dal;

internal class CustomerImplementation : ICustomer
{
    public int Create(Customer item)
    {
        if (DataSource.Customers.Any(c => c?.Id == item.Id))
            throw new DalAlreadyExistsException("Customer already exists");

        DataSource.Customers.Add(item);
        return item.Id;
    }

    public Customer? Read(int id)
    {
        return DataSource.Customers.FirstOrDefault(c => c?.Id == id);
    }

    public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
    {
        if (filter == null)
        {
            return DataSource.Customers
                   .Where(c => c != null)
                   .Select(c => c!)
                   .ToList();
        }
        else return DataSource.Customers.Where(c => c != null && filter(c)).Select(c => c!).ToList();
    }

    public void Update(Customer item)
    {

        int index = DataSource.Customers
        .Select((customer, index) => new { customer, index })
        .Where(x => x.customer?.Id == item.Id)
        .Select(x => x.index)
        .FirstOrDefault(-1);
        if (index == -1)
            throw new DalDoesNotExistException("Customer does not exist");

        DataSource.Customers[index] = item;
    }

    public void Delete(int id)
    {
        int index = DataSource.Customers
        .Select((customer, index) => new { customer, index })
        .Where(x => x.customer?.Id == id)
        .Select(x => x.index)
        .FirstOrDefault(-1);

        if (index == -1)
            throw new DalDoesNotExistException("Customer does not exist");

        DataSource.Customers.RemoveAt(index);
    }
    public Customer? Read(Func<Customer, bool> filter)
    {
        return DataSource.Customers.FirstOrDefault(c => c != null && filter(c));
    }


}
