using LogicaAplicacion.Dtos;
using LogicaAplicacion.Dtos.MapeosDto;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfazRepositorio;
using LogicaNegocio.InterfazServicios;

namespace LogicaAplicacion.NotificacionesPush
{
    public class AltaPushSubscriptions : IAlta<PushSubscribeDto>
    {

        private readonly IRepositorioNotificacionesPush context;

        public AltaPushSubscriptions(IRepositorioNotificacionesPush context)
        {
            this.context = context;
        }

        public PushSubscribeDto Ejecutar(PushSubscribeDto obj)
        {
            PushSubscription subscription = PushSubscribeMapper.FromDto(obj);
            PushSubscription rtn =  this.context.Add(subscription);

            return PushSubscribeMapper.ToDto(rtn);
        }
    }
}
