using HeThongBanDienTu.Data;
using HeThongBanDienTu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongBanDienTu.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchString, int? categoryId)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(p => p.ProductName.Contains(searchString));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        var viewModel = new ProductListViewModel
        {
            Products = await query.OrderBy(p => p.ProductName).ToListAsync(),
            Categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(),
            SearchString = searchString,
            CategoryId = categoryId
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == id);
        return product == null ? NotFound() : View(product);
    }
}
