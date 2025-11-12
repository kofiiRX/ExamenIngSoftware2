using ExamenCupones.Domain.Entities;

namespace ExamenCupones.Domain.Repositories;

public interface ICouponWriteRepository
{
    Task AddAsync(Coupon coupon);
    Task UpdateAsync(Coupon coupon);
    Task DeleteAsync(Coupon coupon);
}
