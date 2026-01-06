namespace Exo4.Mock;

public class FakeDbProduct
{
    public List<Product> Products { get; set; } = new List<Product>
    {
        new Product { Id = Guid.NewGuid(), Name = "iPhone 17", Price = 1000m },
        new Product { Id = Guid.NewGuid(), Name = "PC Dell", Price = 700m },
        new Product { Id = Guid.NewGuid(), Name = "Ecran MSI", Price = 150m }
    };
}