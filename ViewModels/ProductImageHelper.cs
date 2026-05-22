using HeThongBanDienTu.Models;

namespace HeThongBanDienTu.ViewModels;

public static class ProductImageHelper
{
    public static string GetImageUrl(Product product)
    {
        if (!string.IsNullOrWhiteSpace(product.ImageUrl) &&
            product.ImageUrl.StartsWith("/Images/", StringComparison.OrdinalIgnoreCase))
        {
            return product.ImageUrl;
        }

        var name = product.ProductName.ToLowerInvariant();

        if (name.Contains("rog") || name.Contains("gaming"))
        {
            return "/Images/Laptop.jpg";
        }

        if (name.Contains("macbook") || name.Contains("apple"))
        {
            return "/Images/LaptopApple.jpg";
        }

        if (name.Contains("xps") || name.Contains("dell xps"))
        {
            return "/Images/LaptopDeBan.jpg";
        }

        if (name.Contains("iphone"))
        {
            return "/Images/Iphone.jpg";
        }

        if (name.Contains("samsung") || name.Contains("galaxy"))
        {
            return "/Images/Samsung.jpg";
        }

        if (name.Contains("tai nghe") || name.Contains("sony"))
        {
            return "/Images/TaiNghe.jpg";
        }

        if (name.Contains("màn hình") || name.Contains("monitor"))
        {
            return "/Images/ManHinh.jpg";
        }

        if (name.Contains("bàn phím") || name.Contains("logitech"))
        {
            return "/Images/BanPhim.jpg";
        }

        return string.IsNullOrWhiteSpace(product.ImageUrl) ? "/Images/Laptop.jpg" : product.ImageUrl;
    }
}
