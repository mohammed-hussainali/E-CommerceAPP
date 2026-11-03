using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Category
{
    [Key]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Category Name is required")]
    [MaxLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Product>? Products { get; set; }
}
