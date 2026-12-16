using LogicaAplicacion.Dtos.Empresas;
using LogicaAplicacion.Dtos.MapeosDto;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfazServicios;
using LogicaNegocio.ValueObject.TipoPlan;


namespace LogicaAplicacion.EmpresaS
{
    public class AltaEmpresa : IAlta<EmpresaDto>
    {
        private readonly IRepositorioEmpresa _context;
        private readonly IRepositorioTipoPlan _contextTipoPlan;
        private readonly IRepositorioSuscripcion _contextSuscripcion;
        public AltaEmpresa(IRepositorioEmpresa context, IRepositorioTipoPlan contextTipoPlan, IRepositorioSuscripcion contextSuscripcion)
        {
            _context = context;
            _contextTipoPlan = contextTipoPlan;
            _contextSuscripcion = contextSuscripcion;
        }
        public EmpresaDto Ejecutar(EmpresaDto obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj), "El tipo de objeto esta vacio");
            if (obj.TipoPlanes == null || obj.TipoPlanes.Count != 1)
                throw new DomainException("La empresa debe crearse con exactamente un plan inicial");

            var planDto = obj.TipoPlanes[0];
            if (planDto == null)
                throw new DomainException("El plan inicial no es valido");
            if (planDto.destino != PlanDestino.Empresa)
                throw new DomainException("El plan seleccionado no es valido para una empresa");

            Empresa empresa = new Empresa(0, obj.nombre, obj.telefonoContacto);

            TipoPlan plan;
            if (planDto.id > 0)
            {
                plan = _contextTipoPlan.GetById(planDto.id);
            }
            else
            {
                plan = TipoPlanMapper.FromDto(planDto);
            }

            empresa.Planes.Add(plan);
            empresa.Suscripciones.Add(new Suscripcion(null, empresa, plan));

            return EmpresaMapper.ToDto(_context.Add(empresa));
        }
    }
}
