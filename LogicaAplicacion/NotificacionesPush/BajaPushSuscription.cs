using LogicaAplicacion.Dtos.MapeosDto;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios.PushSuscriptions;
using LogicaNegocio.InterfazServicios;
using System.Net;

namespace LogicaAplicacion.NotificacionesPush
{
    public class BajaPushSubscriptions : IBajaPushSubscription
    {

        private readonly IRepositorioNotificacionesPush _context;

        public BajaPushSubscriptions(IRepositorioNotificacionesPush context)
        {
            this._context = context;
        }

        public void Ejecutar(string userId, string endpoint)
        {
            var sub = _context.GetByEndpoint(endpoint);
            if (sub is null || sub.UserId != userId) return;

            _context.Delete(sub.Id);
        }
    }
}
