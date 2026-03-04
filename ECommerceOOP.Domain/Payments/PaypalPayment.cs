using System;

namespace ECommerceOOP.Domain.Payments
{
    public class PaypalPayment : IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount:C} by PayPal.");
        }
    }
}
