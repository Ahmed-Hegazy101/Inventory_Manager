using Inventory_Manager.Models;

namespace Inventory_Manager.ViewModels;

public class SupplierIndexViewModel
{
    public List<Supplier> Suppliers { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public int PageSize { get; set; } = 5;
}