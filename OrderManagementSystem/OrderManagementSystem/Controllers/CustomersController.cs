
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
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

        public async Task<IActionResult> Index(string? searchString)
        {
            var searchTerm = searchString?.Trim();

            ViewData["CurrentFilter"] = searchTerm;

            var customersQuery = _context.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                customersQuery = customersQuery.Where(c =>
                    c.FirstName.Contains(searchTerm) ||
                    c.LastName.Contains(searchTerm) ||
                    c.Email.Contains(searchTerm));
            }

            var customers = await customersQuery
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

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,FirstName,LastName,Email,Phone")] Customer customer)
        {
            if (id != customer.Id)
            {
                return BadRequest();
            }

            customer.FirstName = customer.FirstName?.Trim() ?? string.Empty;
            customer.LastName = customer.LastName?.Trim() ?? string.Empty;
            customer.Email = customer.Email?.Trim() ?? string.Empty;

            customer.Phone = string.IsNullOrWhiteSpace(customer.Phone)
                ? null
                : customer.Phone.Trim();

            ModelState.Clear();
            TryValidateModel(customer);

            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            var existingCustomer = await _context.Customers.FindAsync(id);

            if (existingCustomer == null)
            {
                return NotFound();
            }

            existingCustomer.FirstName = customer.FirstName;
            existingCustomer.LastName = customer.LastName;
            existingCustomer.Email = customer.Email;
            existingCustomer.Phone = customer.Phone;

            try
            {
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Customer updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Customer update conflict.");

                ModelState.AddModelError(
                    string.Empty,
                    "Customer could not be updated. Please reload and try again.");

                return View(customer);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Failed to update customer.");

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update customer. Please try again.");

                return View(customer);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            try
            {
                bool hasOrders = await _context.Orders
                    .AnyAsync(o => o.CustomerId == id);

                if (hasOrders)
                {
                    TempData["ErrorMessage"] =
                        "This customer cannot be deleted because they have existing orders.";

                    return RedirectToAction(nameof(Index));
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Customer deleted successfully.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Failed to delete customer.");

                TempData["ErrorMessage"] =
                    "Unable to delete customer. They may be linked to existing records, or a database error occurred.";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}

