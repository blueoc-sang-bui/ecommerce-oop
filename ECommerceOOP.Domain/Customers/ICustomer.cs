namespace ECommerceOOP.Domain.Customers
{
    public interface ICustomer
    {
        decimal GetDiscount(decimal total);
        string Name { get; }
    }
}
