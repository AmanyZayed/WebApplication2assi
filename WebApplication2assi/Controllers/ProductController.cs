using Microsoft.AspNetCore.Mvc;
using WebApplication2assi.Services;
using WebApplication2assi.Models;

namespace WebApplication2assi.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        // Endpoint 1
        public IActionResult Index()
        {
            var products = _service.GetAll();
            return View(products);
        }

        // Endpoint 2
        public IActionResult Details(int id)
        {
            var product = _service.GetById(id);
            return View(product);
        }

        // Endpoint 3
        [HttpPost]
        public IActionResult Create(Product product)
        {
            _service.Add(product);
            return RedirectToAction("Index");
        }
    }
}