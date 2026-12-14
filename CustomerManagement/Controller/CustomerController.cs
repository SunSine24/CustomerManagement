
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using CustomerManagement.Model;
using CustomerManagement.DbContext;

// ======================================================
// OLD IMPLEMENTATION - ADO.NET
// Preserved for learning and future reference.
// This code is disabled and will not execute.
// ======================================================

#if false

namespace CustomerManagement.Controller
{
    public class CustomerController : Microsoft.AspNetCore.Mvc.Controller
    {
        // SQL Connection String from appsettings.json
        private readonly string connectionString;

        public CustomerController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        /*
        // OLD HARDCODED DATA

        private static List<Customer> customers = new List<Customer>
        {
            new Customer() { CustomerId=1, CustomerName="Rahul", Email="rahul@gmail.com", Age=30, City="Banglore" },
            new Customer() { CustomerId=2, CustomerName="Amit", Email="amit@gmail.com", Age=32, City="Pune" },
        };
        */

        [HttpGet]
        [Route("home/index")]
        public IActionResult Index(string search)
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAllCustomers", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer customer = new Customer();
                            customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            customer.CustomerName = reader["CustomerName"].ToString();
                            customer.Email = reader["Email"].ToString();
                            customer.Age = Convert.ToInt32(reader["Age"]);
                            customer.City = reader["City"].ToString();
                            customers.Add(customer);
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                customers = customers.Where(c =>
                    c.CustomerName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.City.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            ViewBag.Search = search;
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
            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_InsertCustomer", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@CustomerName", SqlDbType.VarChar, 100).Value = customer.CustomerName;
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = customer.Email;
                        cmd.Parameters.Add("@Age", SqlDbType.Int).Value = customer.Age;
                        cmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = customer.City;
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }

            return View(customer);
        }

        [HttpGet]
        [Route("Customer/Details/{id}")]
        public IActionResult Details(int id)
        {
            Customer customer = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetCustomerById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = id;
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer = new Customer();
                            customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            customer.CustomerName = reader["CustomerName"].ToString();
                            customer.Email = reader["Email"].ToString();
                            customer.Age = Convert.ToInt32(reader["Age"]);
                            customer.City = reader["City"].ToString();
                        }
                    }
                }
            }

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/Details/{id}")]
        public IActionResult UpdateDetails(int id, Customer customer)
        {
            customer.CustomerId = id;

            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateCustomer", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@CustomerName", SqlDbType.VarChar, 100).Value = customer.CustomerName;
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = customer.Email;
                        cmd.Parameters.Add("@Age", SqlDbType.Int).Value = customer.Age;
                        cmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = customer.City;
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                TempData["Success"] = "Customer details updated successfully!";
                return RedirectToAction("Details", new { id = id });
            }

            return View("Details", customer);
        }

        // Details page se already loaded customer data receive karta hai.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/EditFromDetails")]
        public IActionResult EditFromDetails(Customer customer)
        {
            return View("Edit", customer);
        }

        [HttpGet]
        [Route("Customer/Edit/{id}")]
        public IActionResult Edit(int id)
        {
            Customer customer = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetCustomerById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = id;
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer = new Customer();
                            customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            customer.CustomerName = reader["CustomerName"].ToString();
                            customer.Email = reader["Email"].ToString();
                            customer.Age = Convert.ToInt32(reader["Age"]);
                            customer.City = reader["City"].ToString();
                        }
                    }
                }
            }

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/Edit/{id}")]
        public IActionResult Edit(int id, Customer customer)
        {
            customer.CustomerId = id;

            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateCustomer", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@CustomerName", SqlDbType.VarChar, 100).Value = customer.CustomerName;
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = customer.Email;
                        cmd.Parameters.Add("@Age", SqlDbType.Int).Value = customer.Age;
                        cmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = customer.City;
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                TempData["Success"] = "Customer updated successfully!";
                return Redirect("/home/index");
            }

            return View(customer);
        }

        // GET: Delete confirmation page
        [HttpGet]
        [Route("Customer/Delete/{id}")]
        public IActionResult Delete(int id)
        {
            Customer customer = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetCustomerById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = id;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer = new Customer();
                            customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            customer.CustomerName = reader["CustomerName"].ToString();
                            customer.Email = reader["Email"].ToString();
                            customer.Age = Convert.ToInt32(reader["Age"]);
                            customer.City = reader["City"].ToString();
                        }
                    }
                }
            }

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Confirm Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/Delete/{id}")]
        public IActionResult DeleteConfirmed(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_DeleteCustomer", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = id;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Success"] = "Customer deleted successfully!";

            return Redirect("/home/index");
        }
    }
}

#endif


// ======================================================
// NEW IMPLEMENTATION - ENTITY FRAMEWORK CORE
// This is the active CustomerController.
// ======================================================

namespace CustomerManagement.Controller
{
    public class CustomerController : Microsoft.AspNetCore.Mvc.Controller
    {
        // EF Core Database Context
        private readonly ApplicationDbContext _context;

        // Constructor - Dependency Injection
        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. CUSTOMER LIST + SEARCH
        [HttpGet]
        [Route("home/index")]
        public async Task<IActionResult> Index(string search)
        {
            var customers = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                customers = customers.Where(c =>
                    c.CustomerName.Contains(search) ||
                    c.Email.Contains(search) ||
                    c.City.Contains(search));
            }

            ViewBag.Search = search;

            return View(await customers.ToListAsync());
        }

        // 2. CREATE - GET
        [HttpGet]
        [Route("Customer/Create")]
        public IActionResult Create()
        {
            return View();
        }

        // 3. CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/Create")]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(customer);
        }

        // 4. DETAILS - GET
        [HttpGet]
        [Route("Customer/Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // 5. UPDATE DETAILS - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/Details/{id}")]
        public async Task<IActionResult> UpdateDetails(int id, Customer customer)
        {
            if (ModelState.IsValid)
            {
                var existingCustomer = await _context.Customers.FindAsync(id);

                if (existingCustomer == null)
                    return NotFound();

                existingCustomer.CustomerName = customer.CustomerName;
                existingCustomer.Email = customer.Email;
                existingCustomer.Age = customer.Age;
                existingCustomer.City = customer.City;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Customer details updated successfully!";

                return RedirectToAction("Details", new { id = id });
            }

            customer.CustomerId = id;
            return View("Details", customer);
        }

        // 6. EDIT FROM DETAILS PAGE
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/EditFromDetails")]
        public IActionResult EditFromDetails(Customer customer)
        {
            return View("Edit", customer);
        }

        // 7. EDIT - GET
        [HttpGet]
        [Route("Customer/Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // 8. EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/Edit/{id}")]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.CustomerId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existingCustomer = await _context.Customers.FindAsync(id);

                if (existingCustomer == null)
                    return NotFound();

                existingCustomer.CustomerName = customer.CustomerName;
                existingCustomer.Email = customer.Email;
                existingCustomer.Age = customer.Age;
                existingCustomer.City = customer.City;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Customer updated successfully!";

                return Redirect("/home/index");
            }

            return View(customer);
        }

        // 9. DELETE - GET
        [HttpGet]
        [Route("Customer/Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // 10. DELETE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Customer/Delete/{id}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Customer deleted successfully!";

            return Redirect("/home/index");
        }
    }
}
