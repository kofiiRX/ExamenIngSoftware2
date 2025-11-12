using ExamenCupones.Application.Dtos;
using ExamenCupones.Application.Mappers;
using ExamenCupones.Application.Requests;
using ExamenCupones.Domain.Entities;
using ExamenCupones.Domain.Repositories;

namespace ExamenCupones.Application.Services;

public class CouponAppService
{
    private readonly ICouponReadRepository _read;
    private readonly ICouponWriteRepository _write;
    private readonly ICouponCodeGenerator _codes;

    public CouponAppService(ICouponReadRepository read, ICouponWriteRepository write, ICouponCodeGenerator codes)
    {
        _read = read; _write = write; _codes = codes;
    }

    public async Task<CouponDto> CreateAsync(CreateCouponRequest req)
    {
        if (!Enum.TryParse<CouponKind>(req.Kind, true, out var kind))
            throw new ArgumentException("Invalid coupon kind. Use PERCENT or FIXED.");
        var c = Coupon.Create(kind, req.Amount, req.ExpiresAt, _codes);
        await _write.AddAsync(c);
        return CouponMapper.ToDto(c);
    }

    public async Task<IReadOnlyList<CouponDto>> ListAsync()
    {
        var all = await _read.GetAllAsync();
        return all.Select(CouponMapper.ToDto).ToList();
    }

    public async Task<CouponDto?> GetByCodeAsync(string code)
    {
        var c = await _read.GetByCodeAsync(code);
        return c is null ? null : CouponMapper.ToDto(c);
    }

    public async Task<(bool found, bool deactivated, CouponDto? coupon)> DeactivateAsync(string code)
    {
        var c = await _read.GetByCodeAsync(code);
        if (c is null) return (false, false, null);
        var changed = c.Deactivate();
        await _write.UpdateAsync(c);
        return (true, changed, CouponMapper.ToDto(c));
    }

    public async Task<bool> DeleteAsync(string code)
    {
        var c = await _read.GetByCodeAsync(code);
        if (c is null) return false;
        await _write.DeleteAsync(c);
        return true;
    }

    public async Task<ValidateCouponResponse?> ValidateAsync(string code, DateTime now)
    {
        var c = await _read.GetByCodeAsync(code);
        if (c is null) return null;
        var r = c.Validate(now);
        return new ValidateCouponResponse { Valid = r.IsValid, Reason = r.Reason };
    }
}
