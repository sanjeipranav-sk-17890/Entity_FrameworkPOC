using System.ComponentModel.DataAnnotations;

namespace EFCorePlayground.Models;

/// <summary>
/// Entity demonstrating one-to-one relationship
/// </summary>
public class CustomerAddress
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Street { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string State { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string ZipCode { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;
    
    public int CustomerId { get; set; }
    
    // Navigation property
    public Customer Customer { get; set; } = null!;
}
