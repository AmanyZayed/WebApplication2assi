using WebApplication2assi.Models;

namespace WebApplication2assi.Services
{
    public interface IProductService
    {
        List<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
    }

    public class ProductService : IProductService
    {
        private static List<Product> products = new();

        public List<Product> GetAll()
        {
            return products;
        }

        public Product GetById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Product product)
        {
            products.Add(product);
        }
    }
}