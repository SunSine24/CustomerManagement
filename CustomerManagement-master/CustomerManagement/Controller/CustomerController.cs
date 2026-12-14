using Microsoft.AspNetCore.Mvc;
using CustomerManagement.Model;
namespace CustomerManagement.Controller
{
    public class CustomerController : Microsoft.AspNetCore.Mvc.Controller
    {

        private static List<Customer> customers = new List<Customer>
        {
            new Customer()
            {
                CustomerId=1,
                CustomerName="Rahul",
                Email="rahul@gmail.com",
                Age=30,
                City="Banglore"
            },
             new Customer()
            {
                CustomerId=2,
                CustomerName="Amit",
                Email="amit@gmail.com",
                Age=32,
                City="Pune"
            },

        };

        [Route("home/index")]
        public IActionResult Index()
        
        
        {
            return View(customers);
        }

        [HttpGet]
        [Route("Customer/Create")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer customer)
        {
            if (ModelState.IsValid) {

                customer.CustomerId = customers.Count + 1;
                customers.Add(customer);
                return RedirectToAction("Index");

            }
            return View();
        }


        public IActionResult Details(int id)
        {
            var customer=customers.FirstOrDefault(x=>x.CustomerId==id);

            if (customer == null) {

                return NotFound();
            }

            else
            {
                return View(customer);
            }
        }
    }
}
