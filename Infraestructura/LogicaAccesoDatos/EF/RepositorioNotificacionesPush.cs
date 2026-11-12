using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepocitorio;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.LogicaAccesoDatos.EF
{
    public class RepositorioNotificacionesPush : IRepositorioNotificacionesPush
    {

        private CuidarteContext _context;
        public RepositorioNotificacionesPush(CuidarteContext context)
        {
            _context = context;
        }

        public PushSubscription Add(PushSubscription obj)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj), "El objeto no puede ser nulo.");
            _context.PushSubscriptions.Add(obj);
            _context.SaveChanges();
            return obj;
        }

        public void Delete(int id)
        {
            PushSubscription pushSubscription = GetById(id);
            if (pushSubscription == null)
            {
                throw new DomainException($"Notificación push con ID {id} no encontrada.");
            }
            _context.PushSubscriptions.Remove(pushSubscription);
            _context.SaveChanges();
        }

        public IEnumerable<PushSubscription> GetAll()
        {
            return _context.PushSubscriptions.ToList();
        }

        public PushSubscription GetById(int id)
        {
            PushSubscription ps=  _context.PushSubscriptions.FirstOrDefault(ps => ps.Id == id);
            if (ps == null)
            {
                throw new DomainException($"Notificación push con ID {id} no encontrada.");
            }
            return ps;
        }

        public PushSubscription Update(PushSubscription obj)
        {
            throw new NotImplementedException();
        }
        public IEnumerable<PushSubscription> GetByUserId(string userId)
        {
            return _context.PushSubscriptions.Where(s => s.UserId == userId).ToList();
        }

        public PushSubscription? GetByEndpoint(string endpoint)
        {
            return _context.PushSubscriptions.FirstOrDefault(s => s.Endpoint == endpoint);
        }
    }
}
