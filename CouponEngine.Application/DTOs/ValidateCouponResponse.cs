namespace CouponEngine.Application.DTOs;

public class ValidateCouponResponse
{
    public decimal OriginalPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; }
    public string Message { get; set; } = string.Empty;
}
