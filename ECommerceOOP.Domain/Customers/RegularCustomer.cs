namespace ECommerceOOP.Domain.Customers
{
    public class RegularCustomer : ICustomer
    {
        public string Name { get; }
        public RegularCustomer(string name) => Name = name;
        public decimal GetDiscount(decimal total) => total * 0.05m; // 5% discount
    }
}
