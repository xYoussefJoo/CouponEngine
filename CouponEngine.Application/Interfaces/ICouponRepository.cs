using CouponEngine.Domain.Entities;

namespace CouponEngine.Application.Interfaces;

public interface ICouponRepository
{
    Task<Coupon?> GetByCodeAsync(string code);
    Task UpdateAsync(Coupon coupon);
}
