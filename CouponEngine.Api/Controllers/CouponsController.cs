using CouponEngine.Application.DTOs;
using CouponEngine.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CouponEngine.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;
    private readonly IValidator<ValidateCouponRequest> _validator;

    public CouponsController(ICouponService couponService, IValidator<ValidateCouponRequest> validator)
    {
        _couponService = couponService;
        _validator = validator;
    }

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateAndApply([FromBody] ValidateCouponRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _couponService.ValidateAndApplyDiscountAsync(request);
        return Ok(response);
    }
}
