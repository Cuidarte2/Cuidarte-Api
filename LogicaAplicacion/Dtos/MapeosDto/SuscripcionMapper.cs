using LogicaAplicacion.Dtos.Suscripciones;
using LogicaAplicacion.Dtos.TipoPlanes;
using LogicaNegocio.Entidades;
namespace LogicaAplicacion.Dtos.MapeosDto
{
	public class SuscripcionMapper
	{
		public static Suscripcion FromDto(SuscripcionDto sDto)
		{
			Suscripcion suscripcion = new Suscripcion(sDto.id, sDto.clienteId,null, sDto.fechaInicio, (DateOnly)sDto.fechaFin);
			return suscripcion;
		}

        public static SuscripcionDto ToDto(Suscripcion suscripcion)
        {
            var planes = suscripcion.Plan == null
                ? new List<TipoPlanDto>()
                : new List<TipoPlanDto> { TipoPlanMapper.ToDto(suscripcion.Plan) };

            return new SuscripcionDto(
                suscripcion.Id,
                suscripcion.ClienteId,
                suscripcion.EmpresaId,
                suscripcion.FechaInicio,
                suscripcion.ProximoCobro,
                suscripcion.Plan?.Precio ?? 0,
                planes
            );
        }



        public static IEnumerable<SuscripcionDto> ToListaDto(IEnumerable<Suscripcion> suscripciones)
		{
			List<SuscripcionDto> aux = new List<SuscripcionDto>();
			foreach (var suscripcion in suscripciones)
			{
				SuscripcionDto suscripcionDto = SuscripcionMapper.ToDto(suscripcion);
				aux.Add(suscripcionDto);
			}
			return aux;
		}
	}
}
