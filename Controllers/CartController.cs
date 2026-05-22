using HeThongBanDienTu.Data;
using HeThongBanDienTu.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HeThongBanDienTu.Controllers;

public class CartController : Controller
{
    private const string CartSessionKey = "Cart";
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(GetCart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            return NotFound();
        }

        if (product.StockQuantity <= 0)
        {
            TempData["Error"] = "Sản phẩm đã hết hàng.";
            return RedirectToAction("Details", "Products", new { id = productId });
        }

        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        quantity = Math.Max(1, quantity);

        if (item == null)
        {
            cart.Add(new CartItemViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ImageUrl = ProductImageHelper.GetImageUrl(product),
                Price = product.Price,
                Quantity = Math.Min(quantity, product.StockQuantity),
                StockQuantity = product.StockQuantity
            });
        }
        else
        {
            item.Quantity = Math.Min(item.Quantity + quantity, product.StockQuantity);
            item.StockQuantity = product.StockQuantity;
        }

        SaveCart(cart);
        TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var product = await _context.Products.FindAsync(productId);
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);

        if (product == null || item == null)
        {
            return NotFound();
        }

        item.Quantity = Math.Clamp(quantity, 1, product.StockQuantity);
        item.StockQuantity = product.StockQuantity;
        SaveCart(cart);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);

        return RedirectToAction(nameof(Index));
    }

    private List<CartItemViewModel> GetCart()
    {
        return HttpContext.Session.GetObject<List<CartItemViewModel>>(CartSessionKey) ?? new List<CartItemViewModel>();
    }

    private void SaveCart(List<CartItemViewModel> cart)
    {
        HttpContext.Session.SetObject(CartSessionKey, cart);
    }
}
