using LogicaAplicacion.Dtos.Clientes;
using LogicaAplicacion.Dtos.TipoPlanes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.Dtos.Suscripciones
{
	public record SuscripcionDto(int id, int? clienteId, int? responsableId, DateOnly fechaInicio, DateOnly? fechaFin,decimal monto, List<TipoPlanDto>? tipoPlanes)
	{
	}
}
