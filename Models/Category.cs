using System.ComponentModel.DataAnnotations;

namespace HeThongBanDienTu.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public List<Product> Products { get; set; } = new();
}
