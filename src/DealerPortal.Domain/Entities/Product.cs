namespace DealerPortal.Domain.Entities;
public sealed class Product
{
    private Product() { }
    public Product(int id, string name, decimal price, bool isActive = true)
    { Id = id; Name = name; Price = price; IsActive = isActive; }
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }
}
