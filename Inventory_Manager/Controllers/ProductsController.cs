using System.Text;
using Inventory_Manager.Data;
using Inventory_Manager.Models;
using Inventory_Manager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Manager.Controllers;

public class ProductsController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Products
    public async Task<IActionResult> Index(string? searchTerm, int? categoryId, int? supplierId, int page = 1)
    {
        if (page < 1) page = 1;

        var query = BuildFilteredQuery(searchTerm, categoryId, supplierId);

        var totalCount = await query.CountAsync();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)PageSize);
        if (page > totalPages) page = totalPages;

        var products = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new ProductIndexViewModel
        {
            Products = products,
            SearchTerm = searchTerm,
            CategoryId = categoryId,
            SupplierId = supplierId,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalCount = totalCount,
            PageSize = PageSize,
            Categories = await GetCategoriesSelectListAsync(categoryId),
            Suppliers = await GetSuppliersSelectListAsync(supplierId)
        };

        return View(viewModel);
    }

    // GET: /Products/ExportCsv
    public async Task<IActionResult> ExportCsv(string? searchTerm, int? categoryId, int? supplierId)
    {
        var products = await BuildFilteredQuery(searchTerm, categoryId, supplierId)
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,SKU,Price,StockQuantity,Category,Brand,Supplier");

        foreach (var p in products)
        {
            sb.AppendLine(string.Join(",",
                p.Id,
                EscapeCsv(p.Name),
                EscapeCsv(p.SKU),
                p.Price.ToString("0.00"),
                p.StockQuantity,
                EscapeCsv(p.Category?.Name ?? ""),
                EscapeCsv(p.Brand?.Name ?? ""),
                EscapeCsv(p.Supplier?.Name ?? "")
            ));
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"products_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }

    // GET: /Products/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null) return NotFound();

        return View(product);
    }

    // GET: /Products/Create
    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel();
        await PopulateDropdownsAsync(model);
        return View(model);
    }

    // POST: /Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        var normalizedSku = model.SKU?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(normalizedSku) &&
            await _context.Products.AsNoTracking().AnyAsync(p => p.SKU == normalizedSku))
        {
            ModelState.AddModelError(nameof(model.SKU), "This SKU already exists. Please enter a unique SKU.");
        }

        if (!await _context.Categories.AnyAsync(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Please select a valid category.");

        if (!await _context.Brands.AnyAsync(b => b.Id == model.BrandId))
            ModelState.AddModelError(nameof(model.BrandId), "Please select a valid brand.");

        if (!await _context.Suppliers.AnyAsync(s => s.Id == model.SupplierId))
            ModelState.AddModelError(nameof(model.SupplierId), "Please select a valid supplier.");

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name.Trim(),
            SKU = normalizedSku,
            Price = Math.Round(model.Price, 2),
            StockQuantity = model.StockQuantity,
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            SupplierId = model.SupplierId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Product '{product.Name}' was created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Products/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return NotFound();

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            SKU = product.SKU,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            SupplierId = product.SupplierId
        };

        await PopulateDropdownsAsync(model);
        return View(model);
    }

    // POST: /Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var normalizedSku = model.SKU?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(normalizedSku) &&
            await _context.Products.AsNoTracking().AnyAsync(p => p.SKU == normalizedSku && p.Id != id))
        {
            ModelState.AddModelError(nameof(model.SKU), "Another product already uses this SKU.");
        }

        if (!await _context.Categories.AnyAsync(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Please select a valid category.");

        if (!await _context.Brands.AnyAsync(b => b.Id == model.BrandId))
            ModelState.AddModelError(nameof(model.BrandId), "Please select a valid brand.");

        if (!await _context.Suppliers.AnyAsync(s => s.Id == model.SupplierId))
            ModelState.AddModelError(nameof(model.SupplierId), "Please select a valid supplier.");

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        var product = await _context.Products.FindAsync(id);
        if (product is null) return NotFound();

        product.Name = model.Name.Trim();
        product.SKU = normalizedSku;
        product.Price = Math.Round(model.Price, 2);
        product.StockQuantity = model.StockQuantity;
        product.CategoryId = model.CategoryId;
        product.BrandId = model.BrandId;
        product.SupplierId = model.SupplierId;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Product '{product.Name}' was updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Products/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null) return NotFound();

        return View(product);
    }

    // POST: /Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            TempData["ErrorMessage"] = "The requested product could not be found.";
            return RedirectToAction(nameof(Index));
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Product '{product.Name}' was deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private IQueryable<Product> BuildFilteredQuery(string? searchTerm, int? categoryId, int? supplierId)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.SKU.Contains(term));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (supplierId.HasValue && supplierId.Value > 0)
        {
            query = query.Where(p => p.SupplierId == supplierId.Value);
        }

        return query;
    }

    private async Task PopulateDropdownsAsync(ProductFormViewModel model)
    {
        model.Categories = await GetCategoriesSelectListAsync(model.CategoryId);
        model.Brands = await GetBrandsSelectListAsync(model.BrandId);
        model.Suppliers = await GetSuppliersSelectListAsync(model.SupplierId);
    }

    private async Task<List<SelectListItem>> GetCategoriesSelectListAsync(int? selectedId)
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = selectedId == c.Id
            })
            .ToListAsync();
    }

    private async Task<List<SelectListItem>> GetBrandsSelectListAsync(int? selectedId)
    {
        return await _context.Brands
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.Name,
                Selected = selectedId == b.Id
            })
            .ToListAsync();
    }

    private async Task<List<SelectListItem>> GetSuppliersSelectListAsync(int? selectedId)
    {
        return await _context.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name,
                Selected = selectedId == s.Id
            })
            .ToListAsync();
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}