using Exo4.Services;
using Microsoft.AspNetCore.Mvc;

namespace Exo4.Controllers;

public class ProductController : Controller
{
    private readonly ProductService _productService;
    
    public ProductController(ProductService productService)
    {
        _productService = productService;
    }
    
    public IActionResult List()
    {
        var products = _productService.GetAllProducts();
        return View(products);
    }
    
    public IActionResult Details(Guid id)
    {
        var product = _productService.GetProductById(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _productService.CreateProduct(product);
        return RedirectToAction("List");
    }
    
    [HttpGet]
    public IActionResult Edit(Guid id)
    {
        var product = _productService.GetProductById(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    [HttpPost]
    public IActionResult Edit(Guid id, Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _productService.UpdateProduct(id, product);
        return RedirectToAction("List");
    }
    
    [HttpGet]
    public IActionResult CreateRandom()
    {
        _productService.CreateRandomProduct();
        return RedirectToAction("List");
    }
    
    [HttpGet]
    public IActionResult Delete(Guid id)
    {
        var success = _productService.DeleteProduct(id);
        if (!success)
        {
            return NotFound();
        }
        return RedirectToAction("List");
    }
}