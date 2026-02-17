using System;
using System.ComponentModel.DataAnnotations;

namespace EFCorePlayground.Models;

/// <summary>
/// Entity demonstrating one-to-many relationship
/// </summary>
public class Order
{
    public int Id { get; set; }
    
    [Required]
    public string OrderNumber { get; set; } = string.Empty;
    
    public DateTime OrderDate { get; set; } = DateTime.Now;
    
    public decimal TotalAmount { get; set; }
    
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    
    public int CustomerId { get; set; }
    
    // Navigation property
    public Customer Customer { get; set; } = null!;
    
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}
