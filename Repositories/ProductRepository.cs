using Exo4.Mock;
using Exo4.Services;

namespace Exo4.Repositories;

public class ProductRepository : IProductRepository
{
    
    private readonly FakeDbProduct _fakeDb;

    public ProductRepository(FakeDbProduct fakeDb)
    {
        _fakeDb = fakeDb;
    }
    
    public List<Product> GetProducts()
    {
        return _fakeDb.Products;
    }
    
    public Product? GetProductById(Guid id)
    {
        return _fakeDb.Products.FirstOrDefault(p => p.Id == id);
    }
    
    public Product CreateProduct(Product product)
    {
        var newProduct = new Product
        {
            Id = Guid.NewGuid(),
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            IsOnDiscount =  product.IsOnDiscount
        };
        
        _fakeDb.Products.Add(newProduct);
        return newProduct;
    }
    
    public Product UpdateProduct(Guid id, Product product)
    {
        var updatedProduct = _fakeDb.Products.FirstOrDefault(p => p.Id == id);
        if (updatedProduct == null)
        {
            throw new Exception("Produit non trouvé");
        }
        
        updatedProduct.Name = product.Name;
        updatedProduct.Price = product.Price;
        updatedProduct.Stock = product.Stock;
        updatedProduct.IsOnDiscount = product.IsOnDiscount;
        return updatedProduct;
    }
    
    public bool DeleteProduct(Guid id)
    {
        var productToDelete = _fakeDb.Products.FirstOrDefault(p => p.Id == id);
        if (productToDelete == null)
        {
            return false;
        }
        _fakeDb.Products.Remove(productToDelete);
        return true;
    }
    
    public Product CreateRandomProduct()
    {
        var random = new Random();
        var randomProduct = new Product
        {
            Id = Guid.NewGuid(),
            Name = RandomService.GenerateRandomString(random.Next(10)),
            Price = (decimal)(random.NextDouble() * 100),
            Stock = random.Next(1, 500)
        };
        
        _fakeDb.Products.Add(randomProduct);
        return randomProduct;
    }
    
}