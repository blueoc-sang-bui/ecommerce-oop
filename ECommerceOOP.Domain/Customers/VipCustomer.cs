namespace ECommerceOOP.Domain.Customers
{
    public class VipCustomer : ICustomer
    {
        public string Name { get; }
        public VipCustomer(string name) => Name = name;
        public decimal GetDiscount(decimal total) => total * 0.15m; // 15% discount
    }
}
