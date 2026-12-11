using Inventory_Manager.Data;
using Inventory_Manager.Models;
using Inventory_Manager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Manager.Controllers;

public class SuppliersController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public SuppliersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Suppliers
    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        if (page < 1) page = 1;

        var query = _context.Suppliers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(s => s.Name.Contains(term) || s.Email.Contains(term));
        }

        var totalCount = await query.CountAsync();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)PageSize);
        if (page > totalPages) page = totalPages;

        var suppliers = await query
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new SupplierIndexViewModel
        {
            Suppliers = suppliers,
            SearchTerm = searchTerm,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalCount = totalCount,
            PageSize = PageSize
        };

        return View(viewModel);
    }

    // GET: /Suppliers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var supplier = await _context.Suppliers
            .AsNoTracking()
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supplier is null) return NotFound();

        return View(supplier);
    }

    // GET: /Suppliers/Create
    public IActionResult Create()
    {
        return View(new SupplierFormViewModel());
    }

    // POST: /Suppliers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var supplier = new Supplier
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim()
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Supplier '{supplier.Name}' was created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Suppliers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var supplier = await _context.Suppliers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (supplier is null) return NotFound();

        var model = new SupplierFormViewModel
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone
        };

        return View(model);
    }

    // POST: /Suppliers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null) return NotFound();

        supplier.Name = model.Name.Trim();
        supplier.Email = model.Email.Trim();
        supplier.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Supplier '{supplier.Name}' was updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Suppliers/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var supplier = await _context.Suppliers
            .AsNoTracking()
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supplier is null) return NotFound();

        return View(supplier);
    }

    // POST: /Suppliers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var supplier = await _context.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supplier is null)
        {
            TempData["ErrorMessage"] = "The requested supplier could not be found.";
            return RedirectToAction(nameof(Index));
        }

        if (supplier.Products.Any())
        {
            TempData["ErrorMessage"] = $"Cannot delete supplier '{supplier.Name}' because {supplier.Products.Count} product(s) are linked to it.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Supplier '{supplier.Name}' was deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}