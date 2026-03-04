using System;

namespace ECommerceOOP.Domain.Payments
{
    public interface IPaymentMethod
    {
        void Pay(decimal amount);
    }
}
