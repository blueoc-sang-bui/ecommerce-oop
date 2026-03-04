using ECommerceOOP.Domain.Payments;
using ECommerceOOP.Domain.Customers;
using ECommerceOOP.Domain.Logging;
using ECommerceOOP.Domain.Orders;

class Program
{
    static void Main()
    {
        var payment = new CreditCardPayment();
        var customer = new VipCustomer("Alice");
        var logger = new ConsoleLogger();

        var order = new Order(payment, customer, logger);
        order.AddItem("Laptop", 1000m);
        order.AddItem("Mouse", 50m);
        order.Checkout();
    }
}
