namespace ECommerceOOP.Domain.Customers
{
    public class PremiumCustomer : ICustomer
    {
        public string Name { get; }
        public PremiumCustomer(string name) => Name = name;
        public decimal GetDiscount(decimal total) => total * 0.10m; // 10% discount
    }
}
