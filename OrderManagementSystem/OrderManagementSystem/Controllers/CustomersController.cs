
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

        private readonly ILogger<CustomersController> _logger;

        public CustomersController(
            ApplicationDbContext context,
            ILogger<CustomersController> logger)
        {
            _context = context;
            _logger = logger;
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
            customer.FirstName = customer.FirstName?.Trim() ?? string.Empty;
            customer.LastName = customer.LastName?.Trim() ?? string.Empty;
            customer.Email = customer.Email?.Trim() ?? string.Empty;

            customer.Phone = string.IsNullOrWhiteSpace(customer.Phone)
                ? null
                : customer.Phone.Trim();

            if (string.IsNullOrWhiteSpace(customer.FirstName))
            {
                ModelState.AddModelError(
                    nameof(customer.FirstName),
                    "First name cannot be empty or spaces.");
            }

            if (string.IsNullOrWhiteSpace(customer.LastName))
            {
                ModelState.AddModelError(
                    nameof(customer.LastName),
                    "Last name cannot be empty or spaces.");
            }

            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            try
            {
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Customer added successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Failed to save customer.");

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to save customer. Please try again.");

                return View(customer);
            }
        }
    }
}

