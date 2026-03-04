using System;

namespace ECommerceOOP.Domain.Payments
{
    public class CreditCardPayment : IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount:C} by Credit Card.");
        }
    }
}
