using LogicaAplicacion.Dtos;
using LogicaAplicacion.Dtos.Suscripciones;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesServicios;
using LogicaNegocio.InterfacesServicios.Mensualidades;
using LogicaNegocio.InterfazServicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PushController : ControllerBase
{
    private IAlta<PushSubscribeDto> _alta;
    public PushController
        (
        IAlta<PushSubscribeDto> alta
        )
    {
        this._alta = alta;

    }
    [HttpPost("Subscribe")]
    public IActionResult Subscribe([FromBody] PushSubscribeDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.Email);

        var conUsuario = dto with { UserId = userId };
        _alta.Ejecutar(conUsuario);

        return NoContent();
    }
}