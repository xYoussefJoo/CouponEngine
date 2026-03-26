using CouponEngine.Domain.Enums;

namespace CouponEngine.Domain.Entities;

public class Coupon
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DiscountType DiscountType { get; set; }
    public decimal Value { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int UsageLimit { get; set; }
    public int TimesUsed { get; set; }
    public decimal MinOrderAmount { get; set; }

    public bool IsValid()
    {
        return DateTime.UtcNow < ExpiryDate && TimesUsed < UsageLimit;
    }

    public bool MeetsMinOrder(decimal cartTotal)
    {
        return cartTotal >= MinOrderAmount;
    }
}
