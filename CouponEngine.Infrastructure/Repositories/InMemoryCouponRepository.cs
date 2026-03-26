using CouponEngine.Application.Interfaces;
using CouponEngine.Domain.Entities;

namespace CouponEngine.Infrastructure.Repositories;

public class InMemoryCouponRepository : ICouponRepository
{
    private readonly List<Coupon> _coupons;

    public InMemoryCouponRepository()
    {
        _coupons = new List<Coupon>
        {
            new Coupon
            {
                Id = Guid.NewGuid(),
                Code = "SAVE10",
                DiscountType = Domain.Enums.DiscountType.Percentage,
                Value = 10,
                MinOrderAmount = 50,
                ExpiryDate = DateTime.UtcNow.AddMonths(1),
                UsageLimit = 100,
                TimesUsed = 0
            },
            new Coupon
            {
                Id = Guid.NewGuid(),
                Code = "MINUS50",
                DiscountType = Domain.Enums.DiscountType.FixedAmount,
                Value = 50,
                MinOrderAmount = 200,
                ExpiryDate = DateTime.UtcNow.AddMonths(1),
                UsageLimit = 50,
                TimesUsed = 0
            },
            new Coupon
            {
                Id = Guid.NewGuid(),
                Code = "EXPIRED",
                DiscountType = Domain.Enums.DiscountType.Percentage,
                Value = 20,
                MinOrderAmount = 0,
                ExpiryDate = DateTime.UtcNow.AddDays(-1),
                UsageLimit = 10,
                TimesUsed = 0
            }
        };
    }

    public Task<Coupon?> GetByCodeAsync(string code)
    {
        var coupon = _coupons.FirstOrDefault(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(coupon);
    }

    public Task UpdateAsync(Coupon coupon)
    {
        var index = _coupons.FindIndex(c => c.Id == coupon.Id);
        if (index >= 0)
        {
            _coupons[index] = coupon;
        }
        return Task.CompletedTask;
    }
}
