using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class Product
{
    [Key]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Product Name is required")]
    [MaxLength(100, ErrorMessage = "Product Name cannot exceed 100 characters")]
    public string? Name { get; set; }

    [MaxLength(500, ErrorMessage = "Product Description cannot exceed 500 characters")]
    public string? Description { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    
    public string? ProductImage { get; set; }

    public Guid CategoryId { get; set; }

    public Category? Category { get; set; }
}

// Alias for backwards compatibility if needed
public class Products : Product
{
}
