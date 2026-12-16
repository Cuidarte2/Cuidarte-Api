
using LogicaAplicacion.Dtos.Empresas;
using LogicaNegocio.Entidades;

namespace LogicaAplicacion.Dtos.MapeosDto
{
	public class EmpresaMapper
	{
        public static Empresa FromDto(EmpresaDto eDto)
        {
            ArgumentNullException.ThrowIfNull(eDto);
            return new Empresa(eDto.id, eDto.nombre, eDto.telefonoContacto);
        }

        public static EmpresaDto ToDto(Empresa empresa)
        {
            ArgumentNullException.ThrowIfNull(empresa);

            return new EmpresaDto(
                empresa.Id,
                empresa.Nombre,
                empresa.TelefonoContacto?.Value,
                TipoPlanMapper.ToListaDto(empresa.Planes.Where(p => !p.Eliminado)).ToList(),
                empresa.Suscripciones
                    .Select(s => SuscripcionMapper.ToDto(s))
                    .ToList());
        }
        public static IEnumerable<EmpresaDto> ToListaDto(IEnumerable<Empresa> empresas)
		{
			List<EmpresaDto> aux = new List<EmpresaDto>();
			foreach (var empresa in empresas)
			{
				EmpresaDto empresaDto = EmpresaMapper.ToDto(empresa);
				aux.Add(empresaDto);
			}
			return aux;
		}
	}
}
