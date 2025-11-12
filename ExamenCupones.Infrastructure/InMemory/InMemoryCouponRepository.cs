using ExamenCupones.Domain.Entities;
using ExamenCupones.Domain.Repositories;

namespace ExamenCupones.Infrastructure.InMemory;

public class InMemoryCouponRepository : ICouponReadRepository, ICouponWriteRepository
{
    private readonly List<Coupon> _coupons = new();
    private readonly object _lock = new();

    public Task AddAsync(Coupon c) { lock(_lock){ _coupons.Add(c);} return Task.CompletedTask; }
    public Task UpdateAsync(Coupon c) => Task.CompletedTask;
    public Task DeleteAsync(Coupon c) { lock(_lock){ _coupons.Remove(c);} return Task.CompletedTask; }
    public Task<Coupon?> GetByCodeAsync(string code) { lock(_lock){ return Task.FromResult(_coupons.FirstOrDefault(x => x.Code.Equals(code, StringComparison.OrdinalIgnoreCase))); } }
    public Task<IReadOnlyList<Coupon>> GetAllAsync() { lock(_lock){ return Task.FromResult((IReadOnlyList<Coupon>)_coupons.ToList()); } }
}
