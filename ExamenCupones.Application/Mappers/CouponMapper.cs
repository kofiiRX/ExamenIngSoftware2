using ExamenCupones.Application.Dtos;
using ExamenCupones.Domain.Entities;

namespace ExamenCupones.Application.Mappers;

public static class CouponMapper
{
    public static CouponDto ToDto(Coupon coupon) => new CouponDto
    {
        Id = coupon.Id,
        Code = coupon.Code,
        Kind = coupon.Kind.ToString(),
        Amount = coupon.Amount,
        IsActive = coupon.IsActive,
        CreatedAt = coupon.CreatedAt,
        ExpiresAt = coupon.ExpiresAt
    };
}
