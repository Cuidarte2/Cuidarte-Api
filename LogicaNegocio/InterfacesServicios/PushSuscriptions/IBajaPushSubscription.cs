using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesServicios.PushSuscriptions
{
    public interface IBajaPushSubscription
    {
        void Ejecutar(string userId, string endpoint);
    }
}
