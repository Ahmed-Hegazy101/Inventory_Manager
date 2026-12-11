using Inventory_Manager.Models;

namespace Inventory_Manager.ViewModels;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalSuppliers { get; set; }
    public int TotalCategories { get; set; }
    public int TotalBrands { get; set; }
    public List<Product> LowStockProducts { get; set; } = new();
}