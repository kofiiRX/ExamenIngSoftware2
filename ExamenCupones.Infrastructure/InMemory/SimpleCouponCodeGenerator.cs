using ExamenCupones.Domain.Repositories;

namespace ExamenCupones.Infrastructure.InMemory;

public class SimpleCouponCodeGenerator : ICouponCodeGenerator
{
    public string GenerateUniqueCode() => Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
}
