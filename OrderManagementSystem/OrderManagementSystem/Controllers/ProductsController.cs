using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            ApplicationDbContext context,
            ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Price,StockQuantity,Category")] Product product)
        {
            product.Name = product.Name?.Trim() ?? string.Empty;
            product.Category = product.Category?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                ModelState.AddModelError(
                    nameof(product.Name),
                    "Product name cannot be empty or spaces.");
            }

            if (string.IsNullOrWhiteSpace(product.Category))
            {
                ModelState.AddModelError(
                    nameof(product.Category),
                    "Category cannot be empty or spaces.");
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Product added successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Failed to save product.");

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to save product. Please try again.");

                return View(product);
            }
        }
    }
}
