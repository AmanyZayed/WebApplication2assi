using WebApplication2assi.Models;

namespace WebApplication2assi.Interfaces
{
    public interface ICustomerService
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        void Add(Customer customer);
    }
}
