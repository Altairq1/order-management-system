
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers
{
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();

            return View(customers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FirstName,LastName,Email,Phone")] Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            customer.FirstName = customer.FirstName.Trim();
            customer.LastName = customer.LastName.Trim();
            customer.Email = customer.Email.Trim();
            customer.Phone = string.IsNullOrWhiteSpace(customer.Phone)
                ? null
                : customer.Phone.Trim();

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Customer added successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
