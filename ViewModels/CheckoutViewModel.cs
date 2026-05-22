using System.ComponentModel.DataAnnotations;

namespace HeThongBanDienTu.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
    [StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Note { get; set; }

    public List<CartItemViewModel> CartItems { get; set; } = new();
    public decimal TotalAmount => CartItems.Sum(item => item.Total);
}
