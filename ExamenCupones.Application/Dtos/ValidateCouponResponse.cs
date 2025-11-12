namespace ExamenCupones.Application.Dtos;

public class ValidateCouponResponse
{
    public bool Valid { get; set; }
    public string? Reason { get; set; }
}
