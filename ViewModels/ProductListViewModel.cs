using HeThongBanDienTu.Models;

namespace HeThongBanDienTu.ViewModels;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public string? SearchString { get; set; }
    public int? CategoryId { get; set; }
}
