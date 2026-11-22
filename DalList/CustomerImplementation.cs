using DalApi;
using DO;

namespace Dal;

internal class CustomerImplementation : ICustomer
{
    public int Create(Customer item)
    {
        if (DataSource.Customers.Any(c => c?.Id == item.Id))
            throw new Exception("Customer already exists");

        DataSource.Customers.Add(item);
        return item.Id;
    }

    public Customer? Read(int id)
    {
        return DataSource.Customers.FirstOrDefault(c => c?.Id == id);
    }

    public List<Customer> ReadAll()
    {
        return DataSource.Customers
            .Where(c => c != null)
            .Select(c => c!)
            .ToList();
    }

    public void Update(Customer item)
    {
        int index = DataSource.Customers.FindIndex(c => c?.Id == item.Id);

        if (index == -1)
            throw new Exception("Customer does not exist");

        DataSource.Customers[index] = item;
    }

    public void Delete(int id)
    {
        int index = DataSource.Customers.FindIndex(c => c?.Id == id);

        if (index == -1)
            throw new Exception("Customer does not exist");

        DataSource.Customers.RemoveAt(index);
    }



}
