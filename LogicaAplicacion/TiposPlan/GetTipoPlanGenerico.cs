using LogicaAplicacion.Dtos.MapeosDto;
using LogicaAplicacion.Dtos.TipoPlanes;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios;
using LogicaNegocio.ValueObject.TipoPlan;

namespace LogicaAplicacion.TiposPlan
{


    public class GetTipoPlanGenerico : IObtenerTipoPlanGeriocos<TipoPlanDto, PlanDestino?>
    {
        private readonly IRepositorioTipoPlan _context;
        public GetTipoPlanGenerico(IRepositorioTipoPlan context) => _context = context;

        public IEnumerable<TipoPlanDto> Ejecutar(PlanDestino? destino = null)
        {
          return TipoPlanMapper.ToListaDto(_context.GetGenericos(destino));

        }
    }
}
