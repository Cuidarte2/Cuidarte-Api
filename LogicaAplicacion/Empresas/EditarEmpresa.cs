using LogicaAplicacion.Dtos.Empresas;
using LogicaAplicacion.Dtos.MapeosDto;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfazServicios;
using LogicaNegocio.ValueObject.TipoPlan;

namespace LogicaAplicacion.Empresas
{
	public class EditarEmpresa : IEditar<EmpresaDto>
	{
		public readonly IRepositorioEmpresa _context;
		public readonly IRepositorioTipoPlan _contextTipoPlan;

		public EditarEmpresa(IRepositorioEmpresa context, IRepositorioTipoPlan contextTipoPlan)
		{
			_context = context;
			_contextTipoPlan = contextTipoPlan;
		}
        public EmpresaDto Ejecutar(EmpresaDto obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj), "El tipo de objeto esta vacio");
            if (obj.id <= 0)
                throw new ArgumentException("El Id de la empresa debe ser mayor a 0");
            Empresa empresa = _context.GetById(obj.id)
                ?? throw new KeyNotFoundException("La empresa no existe");

            empresa.Update(EmpresaMapper.FromDto(obj));

            return EmpresaMapper.ToDto(_context.Update(empresa));
        }
    }
}
