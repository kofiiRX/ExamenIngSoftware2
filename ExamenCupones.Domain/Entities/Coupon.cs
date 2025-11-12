using ExamenCupones.Domain.Repositories;

namespace ExamenCupones.Domain.Entities;

public enum CouponKind { PERCENT, FIXED }

public class Coupon
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public CouponKind Kind { get; private set; }
    public decimal Amount { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    private Coupon() { }

    private Coupon(string code, CouponKind kind, decimal amount, DateTime? expiresAt)
    {
        Id = Guid.NewGuid();
        Code = code;
        Kind = kind;
        Amount = amount;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public static Coupon Create(CouponKind kind, decimal amount, DateTime? expiresAt, ICouponCodeGenerator codeGenerator)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
        if (kind == CouponKind.PERCENT && amount > 100) throw new ArgumentException("Percent coupon cannot be greater than 100.");
        var code = codeGenerator.GenerateUniqueCode();
        return new Coupon(code, kind, amount, expiresAt);
    }

    public bool Deactivate()
    {
        if (!IsActive) return false;
        IsActive = false;
        return true;
    }

    public CouponValidationResult Validate(DateTime now)
    {
        if (!IsActive) return new CouponValidationResult(false, "Coupon is not active.");
        if (ExpiresAt.HasValue && ExpiresAt.Value < now) return new CouponValidationResult(false, "Coupon is expired.");
        return new CouponValidationResult(true, null);
    }
}

public class CouponValidationResult
{
    public bool IsValid { get; }
    public string? Reason { get; }
    public CouponValidationResult(bool isValid, string? reason) { IsValid = isValid; Reason = reason; }
}
