using Infraestructura.LogicaAccesoDatos.Excepciones;
using LogicaAplicacion.Dtos.TipoPlanes;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesServicios;
using LogicaNegocio.InterfazServicios;
using LogicaNegocio.ValueObject.TipoPlan;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiCuidarte.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class TipoPlanController : ControllerBase
	{
		IAlta<TipoPlanDto> _alta;
		IEditar<TipoPlanDto> _editar;
		IEliminar<TipoPlanDto> _eliminar;
		IObtenerTodos<TipoPlanDto> _getAll;
		IObtener<TipoPlanDto> _obtener;
        IObtenerTipoPlanGeriocos<TipoPlanDto,PlanDestino> _obtenerTipoPlanGeriocos;

        public TipoPlanController(
			IAlta<TipoPlanDto> alta,
			IEditar<TipoPlanDto> editar,
			IEliminar<TipoPlanDto> eliminar,
			IObtenerTodos<TipoPlanDto> getAll,
			IObtener<TipoPlanDto> obtener,
            IObtenerTipoPlanGeriocos<TipoPlanDto,PlanDestino> obtenerTipoPlanGeriocos
		)
		{
			_alta = alta;
			_editar = editar;
			_eliminar = eliminar;
			_getAll = getAll;
			_obtener = obtener;
		}

		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		[HttpPost]
		[Route("Crear")]
		public IActionResult Crear(TipoPlanDto tp)
		{
			try
			{
				TipoPlanDto tipoPlanCreado = _alta.Ejecutar(tp);
				return Ok(tipoPlanCreado);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
			catch (UnauthorizedAccessException)
			{
				return Unauthorized(new { message = "No autorizado" });
			}
			catch (NotFoundException ex)
			{
				return NotFound(new { message = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "Hupps hubo un error, intente nuevamente más tarde" });
			}
		}
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		[HttpPut]
		[Route("Editar")]
		public IActionResult Editar(int id, TipoPlanDto tp)
		{
			try
			{
				_editar.Ejecutar(tp);
				return Ok();
			}
			catch (DomainException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
			catch (UnauthorizedAccessException)
			{
				return Unauthorized(new { message = "No autorizado" });
			}
			catch (NotFoundException ex)
			{
				return NotFound(new { message = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "Hupps hubo un error, intente nuevamente más tarde" });
			}
		}
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		[HttpDelete]
		[Route("Eliminar")]
		public IActionResult Eliminar([FromBody] int id)
		{
			try
			{
				_eliminar.Ejecutar(id);
				return Ok();
			}
			catch (DomainException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
			catch (UnauthorizedAccessException)
			{
				return Unauthorized(new { message = "No autorizado" });
			}
			catch (NotFoundException ex)
			{
				return NotFound(new { message = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "Hupps hubo un error, intente nuevamente más tarde" });
			}
		}

		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		[Route("ObtenerPorId")]
		[HttpGet]
		public IActionResult ObtenerPorId(int id)
		{
			try
			{
				TipoPlanDto tp = _obtener.Ejecutar(id);
				if (tp == null)
				{
					throw new DomainException("No se encontro el tipo plan");
				}
				return Ok(tp);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
			catch (UnauthorizedAccessException)
			{
				return Unauthorized(new { message = "No autorizado" });
			}
			catch (NotFoundException ex)
			{
				return NotFound(new { message = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "Hupps hubo un error, intente nuevamente más tarde" });
			}
		}

		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		[HttpGet]
		[Route("ObtenerTodos")]
		public IActionResult ObtenerTodos()
		{
			try
			{
				IEnumerable<TipoPlanDto> tp = _getAll.Ejecutar();
				if (tp == null || !tp.Any())
				{
					throw new DomainException("No se encontraron usuarios");
				}
				return Ok(tp);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
			catch (UnauthorizedAccessException)
			{
				return Unauthorized(new { message = "No autorizado" });
			}
			catch (NotFoundException ex)
			{
				return NotFound(new { message = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "Hupps hubo un error, intente nuevamente más tarde" });
			}
		}

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet]
        [Route("ObtenerGenericos")]
        public IActionResult ObtenerGenericos(PlanDestino planDestino)
        {
            try
            {
                IEnumerable<TipoPlanDto> tp = _obtenerTipoPlanGeriocos.Ejecutar(planDestino);
                if (tp == null || !tp.Any())
                {
                    throw new DomainException("No se encontraron usuarios");
                }
                return Ok(tp);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "No autorizado" });
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Hupps hubo un error, intente nuevamente más tarde" });
            }
        }
    }
}