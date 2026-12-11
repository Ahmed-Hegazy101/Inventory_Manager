using Inventory_Manager.Data;
using Inventory_Manager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Manager.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new DashboardViewModel
        {
            TotalProducts = await _context.Products.AsNoTracking().CountAsync(),
            TotalSuppliers = await _context.Suppliers.AsNoTracking().CountAsync(),
            TotalCategories = await _context.Categories.AsNoTracking().CountAsync(),
            TotalBrands = await _context.Brands.AsNoTracking().CountAsync(),
            LowStockProducts = await _context.Products
                .AsNoTracking()
                .Where(p => p.StockQuantity <= 5)
                .OrderBy(p => p.StockQuantity)
                .ThenBy(p => p.Id)
                .Take(5)
                .ToListAsync()
        };

        return View(viewModel);
    }
}