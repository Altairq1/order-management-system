
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OrderManagementSystem.ViewModels
{
    public class OrderLineInput
    {
        public int? ProductId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;
    }

    public class CreateOrderViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a customer.")]
        public int CustomerId { get; set; }

        public List<OrderLineInput> Items { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> CustomerOptions { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> ProductOptions { get; set; } = new();
    }
}
