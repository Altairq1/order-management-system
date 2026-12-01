using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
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


        public async Task<IActionResult> Index(string? searchString)
        {
            var searchTerm = searchString?.Trim();

            ViewData["CurrentFilter"] = searchTerm;

            var productsQuery = _context.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                productsQuery = productsQuery.Where(p =>
                    p.Name.Contains(searchTerm) ||
                    p.Category.Contains(searchTerm));
            }

            var products = await productsQuery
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

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Category,Price,StockQuantity")] Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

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

            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Category = product.Category;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;

            try
            {
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Product updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Product update conflict.");

                ModelState.AddModelError(
                    string.Empty,
                    "The product could not be updated. Please reload and try again.");

                return View(product);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Failed to update product.");

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update product. Please try again.");

                return View(product);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            bool hasOrders = await _context.OrderItems
                .AnyAsync(item => item.ProductId == id);

            if (hasOrders)
            {
                TempData["ErrorMessage"] =
                    "This product cannot be deleted because it is used in existing orders.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Product deleted successfully.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to delete product with ID {ProductId}.",
                    id);

                TempData["ErrorMessage"] =
                    "Unable to delete product. It may be linked to an order or a database error occurred.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
