using LogicaAplicacion.Dtos.Empresas;
using LogicaAplicacion.Dtos.MapeosDto;
using LogicaAplicacion.Dtos.TipoPlanes;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios.Empresa;
using LogicaNegocio.ValueObject.TipoPlan;

namespace LogicaAplicacion.Empresas
{
    public class EmpresaAgregarPlan: IEmpresaAgregarPlan<TipoPlanDto, EmpresaDto>
    {

        private readonly IRepositorioEmpresa _context;
        private readonly IRepositorioTipoPlan _repositorioTipoPlan;

        public EmpresaAgregarPlan(IRepositorioEmpresa context, IRepositorioTipoPlan repositorioTipoPlan)
        {
            _context = context;
            _repositorioTipoPlan = repositorioTipoPlan;
        }

        public EmpresaDto Ejecutar(int empresaId, TipoPlanDto planDto)
        {
            if (empresaId <= 0)
                throw new ArgumentException("El Id de la empresa debe ser mayor a 0", nameof(empresaId));
            if (planDto == null)
                throw new ArgumentNullException(nameof(planDto), "El plan no puede ser nulo");
            if (planDto.destino != PlanDestino.Empresa)
                throw new DomainException("El plan seleccionado no es valido para una empresa");

            Empresa empresa = _context.GetById(empresaId)
                ?? throw new KeyNotFoundException("La empresa no existe");

            TipoPlan plan = _repositorioTipoPlan.GetById(planDto.id);
            empresa.Planes.Add(plan);
            empresa.Suscripciones.Add(new Suscripcion(null, empresa, plan));

            return EmpresaMapper.ToDto(_context.Update(empresa));
        }
    }
}
