namespace ExamenCupones.Application.Requests;

public class CreateCouponRequest
{
    public string Kind { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
