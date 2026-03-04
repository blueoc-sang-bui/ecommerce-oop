using System;
using System.Collections.Generic;
using ECommerceOOP.Domain.Payments;
using ECommerceOOP.Domain.Customers;
using ECommerceOOP.Domain.Logging;

namespace ECommerceOOP.Domain.Orders
{
    public class Order
    {
        private readonly IPaymentMethod _paymentMethod;
        private readonly ICustomer _customer;
        private readonly ILogger _logger;
        public List<string> Items { get; } = new();
        public decimal Total { get; private set; }

        public Order(IPaymentMethod paymentMethod, ICustomer customer, ILogger logger)
        {
            _paymentMethod = paymentMethod;
            _customer = customer;
            _logger = logger;
        }

        public void AddItem(string item, decimal price)
        {
            Items.Add(item);
            Total += price;
            _logger.Log($"Added item: {item}, price: {price:C}");
        }

        public void Checkout()
        {
            var discount = _customer.GetDiscount(Total);
            var finalAmount = Total - discount;
            _logger.Log($"Customer: {_customer.Name}, Discount: {discount:C}, Final: {finalAmount:C}");
            _paymentMethod.Pay(finalAmount);
            _logger.Log("Checkout complete.");
        }
    }
}
