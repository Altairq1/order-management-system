
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.ViewModels;

namespace OrderManagementSystem.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(
            ApplicationDbContext context,
            ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }
        private async Task LoadOptionsAsync(
            CreateOrderViewModel model)
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();

            model.CustomerOptions = customers.Select(c =>
                new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.FirstName} {c.LastName}"
                }).ToList();

            var products = await _context.Products
                .AsNoTracking()
                .Where(p => p.StockQuantity > 0)
                .OrderBy(p => p.Name)
                .ToListAsync();

            model.ProductOptions = products.Select(p =>
                new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Name} ({p.Price:0.00} €)"
                }).ToList();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateOrderViewModel();

            for (int i = 0; i < 3; i++)
            {
                model.Items.Add(new OrderLineInput());
            }

            await LoadOptionsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateOrderViewModel model)
        {
            model.Items ??= new List<OrderLineInput>();

            if (model.Items.Count == 0 || model.Items.Count > 3)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "An order must contain 1 to 3 product positions.");
            }

            var selectedItems = model.Items
                .Where(i => i.ProductId.HasValue)
                .ToList();

            if (selectedItems.Count == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please select at least one product.");
            }

            var productIds = selectedItems
                .Select(i => i.ProductId!.Value)
                .ToList();

            if (productIds.Distinct().Count() != productIds.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The same product cannot be selected twice.");
            }

            if (!ModelState.IsValid)
            {
                await LoadOptionsAsync(model);
                return View(model);
            }

            bool customerExists = await _context.Customers
                .AnyAsync(c => c.Id == model.CustomerId);

            if (!customerExists)
            {
                ModelState.AddModelError(
                    nameof(model.CustomerId),
                    "The selected customer does not exist.");
            }

            var products = await _context.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            if (products.Count != productIds.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "One or more selected products do not exist.");
            }

            if (!ModelState.IsValid)
            {
                await LoadOptionsAsync(model);
                return View(model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var item in selectedItems
                    .OrderBy(i => i.ProductId))
                {
                    int updatedRows = await _context.Products
                        .Where(p =>
                            p.Id == item.ProductId!.Value &&
                            p.StockQuantity >= item.Quantity)
                        .ExecuteUpdateAsync(setters =>
                            setters.SetProperty(
                                p => p.StockQuantity,
                                p => p.StockQuantity - item.Quantity));


                    if (updatedRows != 1)
                    {
                        await transaction.RollbackAsync();

                        int itemIndex = model.Items.IndexOf(item);

                        ModelState.AddModelError(
                            $"Items[{itemIndex}].Quantity",
                            "Not enough stock for this product.");

                        await LoadOptionsAsync(model);
                        return View(model);
                    }
                }

                var order = new Order
                {
                    CustomerId = model.CustomerId,
                    OrderItems = selectedItems.Select(item =>
                        new OrderItem
                        {
                            ProductId = item.ProductId!.Value,
                            Quantity = item.Quantity,
                            UnitPrice = products[
                                item.ProductId.Value].Price
                        }).ToList()
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    "Order created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) when (
                ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Failed to create order.");

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create order. Please try again.");

                await LoadOptionsAsync(model);
                return View(model);
            }
        }
    }
}
