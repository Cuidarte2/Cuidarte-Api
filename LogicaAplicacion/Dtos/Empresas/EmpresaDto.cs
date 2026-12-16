using LogicaAplicacion.Dtos.Suscripciones;
using LogicaAplicacion.Dtos.TipoPlanes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.Dtos.Empresas
{
	public record EmpresaDto(int id, string nombre, string telefonoContacto,List<TipoPlanDto> TipoPlanes,List<SuscripcionDto>? suscripciones)
	{
	}
}
