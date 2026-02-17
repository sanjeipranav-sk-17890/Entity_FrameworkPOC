namespace EFCorePlayground.Models;

/// <summary>
/// Join entity for Order-Product relationship
/// </summary>
public class OrderItem
{
    public int Id { get; set; }
    
    public int OrderId { get; set; }
    
    public int ProductId { get; set; }
    
    public int Quantity { get; set; }
    
    public decimal UnitPrice { get; set; }
    
    public decimal Discount { get; set; }
    
    public decimal TotalPrice => (UnitPrice * Quantity) - Discount;
    
    // Navigation properties
    public Order Order { get; set; } = null!;
    
    public Product Product { get; set; } = null!;
}
