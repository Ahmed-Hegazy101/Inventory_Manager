using System.ComponentModel.DataAnnotations;

namespace Inventory_Manager.Models;

public class Supplier
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Supplier name is required.")]
    [MaxLength(120, ErrorMessage = "Supplier name cannot exceed 120 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [MaxLength(254, ErrorMessage = "Email cannot exceed 254 characters.")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30, ErrorMessage = "Phone cannot exceed 30 characters.")]
    public string? Phone { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}