using LogicaNegocio.Entidades;
using LogicaNegocio.InterfazRepositorio;


namespace LogicaNegocio.InterfacesRepocitorio
{
    public interface IRepositorioNotificacionesPush : IRepositorio<PushSubscription>
    {
        IEnumerable<PushSubscription> GetByUserId(string userId);
        PushSubscription? GetByEndpoint(string endpoint);
    }
}
