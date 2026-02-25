using WebApplication2assi.Interfaces;
using WebApplication2assi.Models;

namespace WebApplication2assi.Services
{
    public class CustomerService : ICustomerService
    {
        private static List<Customer> customers = new();

        public List<Customer> GetAll()
        {
            return customers;
        }

        public Customer GetById(int id)
        {
            return customers.FirstOrDefault(c => c.Id == id);
        }

        public void Add(Customer customer)
        {
            customers.Add(customer);
        }
    }
}