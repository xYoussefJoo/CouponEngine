using CouponEngine.Application.DTOs;

namespace CouponEngine.Application.Interfaces;

public interface ICouponService
{
    Task<ValidateCouponResponse> ValidateAndApplyDiscountAsync(ValidateCouponRequest request);
}
