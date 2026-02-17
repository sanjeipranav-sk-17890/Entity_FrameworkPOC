using System.ComponentModel.DataAnnotations;

namespace EFCorePlayground.Models;

/// <summary>
/// Product entity for many-to-many relationship demonstration
/// </summary>
public class Product
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public decimal Price { get; set; }
    
    public int StockQuantity { get; set; }
    
    public string? SKU { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    
    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}
