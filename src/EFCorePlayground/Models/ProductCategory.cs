namespace EFCorePlayground.Models;

/// <summary>
/// Join entity for Product-Category many-to-many relationship
/// </summary>
public class ProductCategory
{
    public int ProductId { get; set; }
    
    public int CategoryId { get; set; }
    
    // Navigation properties
    public Product Product { get; set; } = null!;
    
    public Category Category { get; set; } = null!;
}
