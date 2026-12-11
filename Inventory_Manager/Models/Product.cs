using System.ComponentModel.DataAnnotations;

namespace Inventory_Manager.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [MaxLength(120, ErrorMessage = "Product name cannot exceed 120 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "SKU is required.")]
    [MaxLength(40, ErrorMessage = "SKU cannot exceed 40 characters.")]
    public string SKU { get; set; } = string.Empty;

    [Range(0.01, 9999999999999999.99, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }

    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Display(Name = "Brand")]
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    [Display(Name = "Supplier")]
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
}