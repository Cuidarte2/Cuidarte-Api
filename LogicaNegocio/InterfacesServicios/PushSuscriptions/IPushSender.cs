using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesServicios.PushSuscriptions
{
    public interface IPushSender
    {
        Task SendToUserAsync(string userId, string title, string body, string? url, CancellationToken ct);
        Task SendToAllAsync(string title, string body, string? url, CancellationToken ct);
    }
}
