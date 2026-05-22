using HeThongBanDienTu.Data;
using HeThongBanDienTu.Models;
using HeThongBanDienTu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongBanDienTu.Controllers;

public class OrdersController : Controller
{
    private const string CartSessionKey = "Cart";
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Checkout()
    {
        var cart = GetCart();
        if (!cart.Any())
        {
            return RedirectToAction("Index", "Cart");
        }

        return View(new CheckoutViewModel { CartItems = cart });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel viewModel)
    {
        var cart = GetCart();
        if (!cart.Any())
        {
            ModelState.AddModelError(string.Empty, "Giỏ hàng đang trống.");
        }

        viewModel.CartItems = cart;
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var productIds = cart.Select(x => x.ProductId).ToList();
        var products = await _context.Products.Where(p => productIds.Contains(p.ProductId)).ToListAsync();

        foreach (var item in cart)
        {
            var product = products.FirstOrDefault(p => p.ProductId == item.ProductId);
            if (product == null || item.Quantity > product.StockQuantity)
            {
                ModelState.AddModelError(string.Empty, $"Sản phẩm {item.ProductName} không đủ tồn kho.");
                return View(viewModel);
            }
        }

        var order = new Order
        {
            CustomerName = viewModel.CustomerName,
            Phone = viewModel.Phone,
            Address = viewModel.Address,
            Note = viewModel.Note,
            Status = "Mới",
            CreatedAt = DateTime.Now,
            TotalAmount = cart.Sum(x => x.Total)
        };

        foreach (var item in cart)
        {
            var product = products.First(p => p.ProductId == item.ProductId);
            product.StockQuantity -= item.Quantity;

            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Price
            });
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        HttpContext.Session.Remove(CartSessionKey);

        return RedirectToAction(nameof(Success), new { id = order.OrderId });
    }

    public async Task<IActionResult> Success(int id)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id);
        return order == null ? NotFound() : View(order);
    }

    private List<CartItemViewModel> GetCart()
    {
        return HttpContext.Session.GetObject<List<CartItemViewModel>>(CartSessionKey) ?? new List<CartItemViewModel>();
    }
}
