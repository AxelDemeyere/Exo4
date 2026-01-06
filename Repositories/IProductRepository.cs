namespace Exo4.Repositories;

public interface IProductRepository
{
    List<Product> GetProducts();
    Product? GetProductById(Guid id);
    Product CreateProduct(Product product);
    Product UpdateProduct(Guid id, Product product);
    bool DeleteProduct(Guid id);
    Product CreateRandomProduct();
}