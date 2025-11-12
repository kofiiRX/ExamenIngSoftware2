using Microsoft.AspNetCore.Mvc;
using ExamenCupones.Application.Dtos;
using ExamenCupones.Application.Requests;
using ExamenCupones.Application.Services;

namespace ExamenCupones.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly CouponAppService _svc;
    public CouponsController(CouponAppService svc) => _svc = svc;

    [HttpPost]
    public async Task<ActionResult<CouponDto>> Create([FromBody] CreateCouponRequest req)
    {
        try { return Ok(await _svc.CreateAsync(req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CouponDto>>> GetAll() => Ok(await _svc.ListAsync());

    [HttpGet("{code}")]
    public async Task<ActionResult<CouponDto>> Get(string code)
    {
        var c = await _svc.GetByCodeAsync(code);
        return c is null ? NotFound() : Ok(c);
    }

    [HttpPost("{code}/deactivate")]
    public async Task<ActionResult> Deactivate(string code)
    {
        var (found, changed, c) = await _svc.DeactivateAsync(code);
        if (!found) return NotFound();
        return Ok(new { c, alreadyInactive = !changed });
    }

    [HttpDelete("{code}")]
    public async Task<ActionResult> Delete(string code)
    {
        var ok = await _svc.DeleteAsync(code);
        return ok ? NoContent() : NotFound();
    }

    [HttpGet("{code}/validate")]
    public async Task<ActionResult<ValidateCouponResponse>> Validate(string code)
    {
        var r = await _svc.ValidateAsync(code, DateTime.UtcNow);
        return r is null ? NotFound() : Ok(r);
    }
}
