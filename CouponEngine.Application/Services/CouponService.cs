using CouponEngine.Application.DTOs;
using CouponEngine.Application.Interfaces;
using CouponEngine.Domain.Enums;

namespace CouponEngine.Application.Services;

public class CouponService : ICouponService
{
    private readonly ICouponRepository _couponRepository;

    public CouponService(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    public async Task<ValidateCouponResponse> ValidateAndApplyDiscountAsync(ValidateCouponRequest request)
    {
        var coupon = await _couponRepository.GetByCodeAsync(request.Code);

        // Coupon existence check
        if (coupon == null)
        {
            throw new ArgumentException("Coupon not found or invalid coupon code.");
        }

        // Validity check (Expiration and Usage Limit)
        if (!coupon.IsValid())
        {
            throw new InvalidOperationException("Coupon has expired or usage limit reached.");
        }

        // Minimum order check
        if (!coupon.MeetsMinOrder(request.CartTotal))
        {
            throw new InvalidOperationException($"Cart total must be at least {coupon.MinOrderAmount} to use this coupon.");
        }

        // Calculate discount
        decimal discountAmount = 0;
        if (coupon.DiscountType == DiscountType.Percentage)
        {
            discountAmount = request.CartTotal * (coupon.Value / 100m);
        }
        else if (coupon.DiscountType == DiscountType.FixedAmount)
        {
            discountAmount = coupon.Value;
        }

        // Ensure we don't discount more than the cart total
        if (discountAmount > request.CartTotal)
        {
            discountAmount = request.CartTotal;
        }

        var finalPrice = request.CartTotal - discountAmount;

        // Increase usage
        coupon.TimesUsed++;
        await _couponRepository.UpdateAsync(coupon);

        return new ValidateCouponResponse
        {
            OriginalPrice = request.CartTotal,
            DiscountAmount = discountAmount,
            FinalPrice = finalPrice,
            Message = "Coupon applied successfully."
        };
    }
}
