using Microsoft.AspNetCore.Mvc;
using WebApplication2assi.Models;
using System.Collections.Generic;

namespace WebApplication2assi.Controllers
{
    public class CustomerController : Controller
    {
        private static List<Customer> customers = new();

        public IActionResult Index()
        {
            return View(customers);
        }

        public IActionResult Details(int id)
        {
            var customer = customers.FirstOrDefault(c => c.Id == id);
            return View(customer);
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            customers.Add(customer);
            return RedirectToAction("Index");
        }
    }
}