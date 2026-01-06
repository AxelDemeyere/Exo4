using System.ComponentModel.DataAnnotations;

namespace Exo4.Models;

public class ProductViewModel 
{
    [Key]
    public Guid Id { get; set; }

    [Required] 
    [Display(Name = "Nom")] 
    public string Name { get; set; } = "";
    
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
    [Display(Name = "Prix")]
    public decimal Price { get; set; }
    
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Le stock ne peut pas être négatif")]
    [Display(Name = "Stock")]
    public int Stock { get; set; }

    [Display(Name = "En promotion")] public bool IsOnDiscount { get; set; } = false;
    
    public ProductViewModel() {}
    
    public ProductViewModel(Guid id, string name, decimal price, int stock,  bool isOnDiscount)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
        IsOnDiscount = isOnDiscount;
    }
    
    
}