using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Entidades
{
    public class PushSubscription
    {
        public int Id { get; private set; }
        public string UserId { get; private set; } = default!;
        public string Endpoint { get; private set; } = default!;
        public string P256dh { get; private set; } = default!;
        public string Auth { get; private set; } = default!;
        public DateTime CreatedAt { get; private set; }

        private PushSubscription() { }

        public static PushSubscription Create(string userId, string endpoint, string p256dh, string auth)
        {
            if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("userId requerido");
            if (string.IsNullOrWhiteSpace(endpoint)) throw new ArgumentException("endpoint requerido");
            if (string.IsNullOrWhiteSpace(p256dh)) throw new ArgumentException("p256dh requerido");
            if (string.IsNullOrWhiteSpace(auth)) throw new ArgumentException("auth requerido");

            return new PushSubscription
            {
                Id = 0,
                UserId = userId,
                Endpoint = endpoint,
                P256dh = p256dh,
                Auth = auth,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
