using LogicaAplicacion.Dtos;
using LogicaAplicacion.NotificacionesPush;
using LogicaNegocio.InterfacesServicios.PushSuscriptions;
using LogicaNegocio.InterfazServicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PushController : ControllerBase
{
    private IAlta<PushSubscribeDto> _alta;
    private IBajaPushSubscription _baja;
    public PushController
        (
        IAlta<PushSubscribeDto> alta,
        IBajaPushSubscription _baja
        )
    {
        this._alta = alta;
        this._baja = _baja;
    }
    [HttpPost("Subscribe")]
    public IActionResult Subscribe([FromBody] PushSubscribeDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.Email);

        var conUsuario = dto with { UserId = userId };
        _alta.Ejecutar(conUsuario);

        return NoContent();
    }

    [HttpDelete("Unsubscribe")]
    public IActionResult Unsubscribe([FromBody] BajaPushDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        _baja.Ejecutar(userId, dto.Endpoint); 
        return NoContent();
    }
}