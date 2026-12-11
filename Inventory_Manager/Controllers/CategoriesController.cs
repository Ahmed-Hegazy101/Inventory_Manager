using Inventory_Manager.Data;
using Inventory_Manager.Models;
using Inventory_Manager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Manager.Controllers;

public class CategoriesController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Categories
    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        var vm = await BuildListViewModelAsync(searchTerm, page);
        return View(vm);
    }

    // GET: /Categories/ListPartial
    public async Task<IActionResult> ListPartial(string? searchTerm, int page = 1)
    {
        var vm = await BuildListViewModelAsync(searchTerm, page);
        return PartialView("_ListPartial", vm);
    }

    // GET: /Categories/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Select(c => new LookupItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count
            })
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null) return NotFound();

        return PartialView("_DetailsPartial", category);
    }

    // GET: /Categories/CreateForm
    public IActionResult CreateForm()
    {
        return PartialView("_FormPartial", new LookupFormViewModel());
    }

    // POST: /Categories/CreateAjax
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAjax(LookupFormViewModel model)
    {
        var normalizedName = model.Name?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(normalizedName) &&
            await _context.Categories.AsNoTracking().AnyAsync(c => c.Name == normalizedName))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_FormPartial", model);
        }

        var category = new Category
        {
            Name = normalizedName,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Category '{category.Name}' created successfully." });
    }

    // GET: /Categories/EditForm/5
    public async Task<IActionResult> EditForm(int id)
    {
        var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();

        var vm = new LookupFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };

        return PartialView("_FormPartial", vm);
    }

    // POST: /Categories/EditAjax/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAjax(int id, LookupFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var normalizedName = model.Name?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(normalizedName) &&
            await _context.Categories.AsNoTracking().AnyAsync(c => c.Name == normalizedName && c.Id != id))
        {
            ModelState.AddModelError(nameof(model.Name), "Another category already uses this name.");
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_FormPartial", model);
        }

        var category = await _context.Categories.FindAsync(id);
        if (category is null) return NotFound();

        category.Name = normalizedName;
        category.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Category '{category.Name}' updated successfully." });
    }

    // POST: /Categories/DeleteAjax/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAjax(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return Json(new { success = false, message = "Category not found." });
        }

        if (category.Products.Any())
        {
            return Json(new
            {
                success = false,
                message = $"Cannot delete category '{category.Name}' because {category.Products.Count} product(s) are linked to it."
            });
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Category '{category.Name}' deleted successfully." });
    }

    private async Task<LookupListViewModel> BuildListViewModelAsync(string? searchTerm, int page)
    {
        if (page < 1) page = 1;

        var query = _context.Categories.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(c => c.Name.Contains(term));
        }

        var totalCount = await query.CountAsync();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)PageSize);
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(c => new LookupItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count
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