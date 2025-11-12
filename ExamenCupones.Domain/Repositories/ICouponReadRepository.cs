using ExamenCupones.Domain.Entities;

namespace ExamenCupones.Domain.Repositories;

public interface ICouponReadRepository
{
    Task<Coupon?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Coupon>> GetAllAsync();
}
