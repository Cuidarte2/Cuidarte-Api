using System.Net;
using System.Text.Json;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios.PushSuscriptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WebPush;
using PushSubscriptionEntidad = LogicaNegocio.Entidades.PushSubscription;

namespace Infraestructura.LogicaAccesoDatos.Servicios
{
    public class WebPushSender : IPushSender
    {
        private readonly IRepositorioNotificacionesPush _repo;
        private readonly ILogger<WebPushSender> _log;
        private readonly WebPushClient _client = new();
        private readonly VapidDetails _vapid;

        public WebPushSender(
            IConfiguration config,
            IRepositorioNotificacionesPush repo,
            ILogger<WebPushSender> log)
        {
            _repo = repo;
            _log = log;
            _vapid = new VapidDetails(
                config["Vapid:Subject"]!,
                config["Vapid:PublicKey"]!,
                config["Vapid:PrivateKey"]!);
        }

        public Task SendToUserAsync(string userId, string title, string body, string? url, CancellationToken ct) =>
            EnviarAsync(_repo.GetByUserId(userId), title, body, url, ct);

        public Task SendToAllAsync(string title, string body, string? url, CancellationToken ct) =>
            EnviarAsync(_repo.GetAll(), title, body, url, ct);

        private async Task EnviarAsync(
            IEnumerable<PushSubscriptionEntidad> subscriptions,
            string title, string body, string? url, CancellationToken ct)
        {
            var payload = JsonSerializer.Serialize(new { title, body, url });

            foreach (var s in subscriptions.ToList())
            {
                try
                {
                    var target = new WebPush.PushSubscription(s.Endpoint, s.P256dh, s.Auth);
                    await _client.SendNotificationAsync(target, payload, _vapid, ct);
                }
                catch (WebPushException ex) when (
                    ex.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
                {
                    _repo.Delete(s.Id); // suscripción caducada
                }
                catch (Exception ex)
                {
                    _log.LogWarning(ex, "Fallo enviando push a {Endpoint}", s.Endpoint);
                }
            }
        }
    }
}