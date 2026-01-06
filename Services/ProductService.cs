using Exo4.Repositories;

namespace Exo4.Services;

public class ProductService(IProductRepository productRepository)
{

    public List<Product> GetAllProducts()
    {
        return productRepository.GetProducts();
    }
    
    public Product? GetProductById(Guid id)
    {
        return productRepository.GetProductById(id);
    }
    
    public void CreateProduct(Product product)
    {
        productRepository.CreateProduct(product);
    }
    
    public void UpdateProduct(Guid id, Product product)
    {
        productRepository.UpdateProduct(id, product);
    }
    
    public bool DeleteProduct(Guid id)
    {
        return productRepository.DeleteProduct(id);
    }
    
    public void CreateRandomProduct()
    {
        productRepository.CreateRandomProduct();
    }
}