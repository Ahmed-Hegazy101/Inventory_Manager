using Inventory_Manager.Data;
using Inventory_Manager.Models;
using Inventory_Manager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Manager.Controllers;

public class BrandsController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public BrandsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Brands
    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        var vm = await BuildListViewModelAsync(searchTerm, page);
        return View(vm);
    }

    // GET: /Brands/ListPartial
    public async Task<IActionResult> ListPartial(string? searchTerm, int page = 1)
    {
        var vm = await BuildListViewModelAsync(searchTerm, page);
        return PartialView("_ListPartial", vm);
    }

    // GET: /Brands/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var brand = await _context.Brands
            .AsNoTracking()
            .Select(b => new LookupItemViewModel
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                ProductCount = b.Products.Count
            })
            .FirstOrDefaultAsync(b => b.Id == id);

        if (brand is null) return NotFound();

        return PartialView("_DetailsPartial", brand);
    }

    // GET: /Brands/CreateForm
    public IActionResult CreateForm()
    {
        return PartialView("_FormPartial", new LookupFormViewModel());
    }

    // POST: /Brands/CreateAjax
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAjax(LookupFormViewModel model)
    {
        var normalizedName = model.Name?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(normalizedName) &&
            await _context.Brands.AsNoTracking().AnyAsync(b => b.Name == normalizedName))
        {
            ModelState.AddModelError(nameof(model.Name), "A brand with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_FormPartial", model);
        }

        var brand = new Brand
        {
            Name = normalizedName,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
        };

        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Brand '{brand.Name}' created successfully." });
    }

    // GET: /Brands/EditForm/5
    public async Task<IActionResult> EditForm(int id)
    {
        var brand = await _context.Brands.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        if (brand is null) return NotFound();

        var vm = new LookupFormViewModel
        {
            Id = brand.Id,
            Name = brand.Name,
            Description = brand.Description
        };

        return PartialView("_FormPartial", vm);
    }

    // POST: /Brands/EditAjax/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAjax(int id, LookupFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var normalizedName = model.Name?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(normalizedName) &&
            await _context.Brands.AsNoTracking().AnyAsync(b => b.Name == normalizedName && b.Id != id))
        {
            ModelState.AddModelError(nameof(model.Name), "Another brand already uses this name.");
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_FormPartial", model);
        }

        var brand = await _context.Brands.FindAsync(id);
        if (brand is null) return NotFound();

        brand.Name = normalizedName;
        brand.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Brand '{brand.Name}' updated successfully." });
    }

    // POST: /Brands/DeleteAjax/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAjax(int id)
    {
        var brand = await _context.Brands
            .Include(b => b.Products)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (brand is null)
        {
            return Json(new { success = false, message = "Brand not found." });
        }

        if (brand.Products.Any())
        {
            return Json(new
            {
                success = false,
                message = $"Cannot delete brand '{brand.Name}' because {brand.Products.Count} product(s) are linked to it."
            });
        }

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Brand '{brand.Name}' deleted successfully." });
    }

    private async Task<LookupListViewModel> BuildListViewModelAsync(string? searchTerm, int page)
    {
        if (page < 1) page = 1;

        var query = _context.Brands.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(b => b.Name.Contains(term));
        }

        var totalCount = await query.CountAsync();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)PageSize);
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderBy(b => b.Name)
            .ThenBy(b => b.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(b => new LookupItemViewModel
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                ProductCount = b.Products.Count
            })
            .ToListAsync();

        return new LookupListViewModel
        {
            Items = items,
            SearchTerm = searchTerm,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalCount = totalCount,
            PageSize = PageSize
        };
    }
}