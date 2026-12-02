
using System.ComponentModel.DataAnnotations;
using OrderManagementSystem.Models;
using OrderManagementSystem.ViewModels;
using Xunit;

namespace OrderManagementSystem.Tests
{
    public class OrderTests
    {
        [Fact]
        public void OrderTotal_WithTwoProducts_IsCorrect()
        {
            var order = new Order
            {
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Quantity = 2,
                        UnitPrice = 32.99m
                    },
                    new OrderItem
                    {
                        Quantity = 2,
                        UnitPrice = 29.99m
                    }
                }
            };

            Assert.Equal(125.96m, order.TotalAmount);
        }

        [Fact]
        public void EmptyOrder_HasZeroTotal()
        {
            var order = new Order();

            Assert.Equal(0m, order.TotalAmount);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void InvalidQuantity_IsRejected(int quantity)
        {
            var item = new OrderLineInput
            {
                Quantity = quantity
            };

            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateProperty(
                item.Quantity,
                new ValidationContext(item)
                {
                    MemberName = nameof(item.Quantity)
                },
                results);

            Assert.False(isValid);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(15)]
        public void ValidQuantity_IsAccepted(int quantity)
        {
            var item = new OrderLineInput
            {
                Quantity = quantity
            };

            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateProperty(
                item.Quantity,
                new ValidationContext(item)
                {
                    MemberName = nameof(item.Quantity)
                },
                results);

            Assert.True(isValid);
        }

        [Fact]
        public void NegativeStockQuantity_IsRejected()
        {
            var product = new Product
            {
                StockQuantity = -5
            };

            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateProperty(
                product.StockQuantity,
                new ValidationContext(product)
                {
                    MemberName = nameof(product.StockQuantity)
                },
                results);

            Assert.False(isValid);
        }
    }
}