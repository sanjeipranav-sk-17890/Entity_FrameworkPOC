using System;
using System.ComponentModel.DataAnnotations;

namespace EFCorePlayground.Models;

/// <summary>
/// Basic entity demonstrating simple CRUD operations
/// </summary>
public class Customer
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [EmailAddress]
    [MaxLength(150)]
    public string? Email { get; set; }
    
    [Phone]
    public string? Phone { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    public DateTime? LastModifiedDate { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    
    public CustomerAddress? Address { get; set; }
}
