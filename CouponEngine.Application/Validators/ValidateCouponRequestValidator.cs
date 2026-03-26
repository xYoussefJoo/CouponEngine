using CouponEngine.Application.DTOs;
using FluentValidation;

namespace CouponEngine.Application.Validators;

public class ValidateCouponRequestValidator : AbstractValidator<ValidateCouponRequest>
{
    public ValidateCouponRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Coupon code is required.")
            .MaximumLength(50).WithMessage("Coupon code cannot exceed 50 characters.");

        RuleFor(x => x.CartTotal)
            .GreaterThan(0).WithMessage("Cart total must be greater than zero.");
    }
}
