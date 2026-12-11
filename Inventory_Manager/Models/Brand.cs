using System.ComponentModel.DataAnnotations;

namespace Inventory_Manager.Models;

public class Brand
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Brand name is required.")]
    [MaxLength(80, ErrorMessage = "Brand name cannot exceed 80 characters.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}