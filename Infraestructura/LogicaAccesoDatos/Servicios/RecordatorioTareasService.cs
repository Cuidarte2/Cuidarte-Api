using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.LogicaAccesoDatos.Servicios
{
    using Infraestructura.LogicaAccesoDatos.EF;
    using LogicaNegocio.Entidades;
    using LogicaNegocio.InterfacesRepocitorio;
    using LogicaNegocio.InterfacesServicios.PushSuscriptions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    public class RecordatorioTareasService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RecordatorioTareasService> _log;
        private readonly TimeSpan _horaManana;
        private readonly TimeSpan _horaTarde;
        private static readonly TimeZoneInfo Zona = ObtenerZona();

        private DateTime _ultimoAvisoManana;
        private DateTime _ultimoAvisoTarde;
        private static readonly TimeSpan Ventana = TimeSpan.FromMinutes(30);
        private static bool EnVentana(TimeSpan hora, TimeSpan actual) => actual >= hora && actual < hora + Ventana;
        public RecordatorioTareasService(
            IServiceScopeFactory scopeFactory,
            IConfiguration config,
            ILogger<RecordatorioTareasService> log)
        {
            _scopeFactory = scopeFactory;
            _log = log;
            _horaManana = Parametros.HoraManana;
            _horaTarde = Parametros.HoraTarde;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

                    var ahora = TimeZoneInfo.ConvertTime(DateTime.UtcNow, Zona);
                    var hoy = ahora.Date;

                    if (EnVentana(_horaManana, ahora.TimeOfDay) && _ultimoAvisoManana < hoy)
                    {
                        _ultimoAvisoManana = hoy;
                        await Avisar(hoy, "Tareas de hoy", "Hoy tienes {0} tarea(s)", stoppingToken);
                    }

                    if (EnVentana(_horaTarde, ahora.TimeOfDay) && _ultimoAvisoTarde < hoy)
                    {
                        _ultimoAvisoTarde = hoy;
                        await Avisar(hoy.AddDays(1), "Tareas de mañana", "Mañana tienes {0} tarea(s)", stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception ex) { _log.LogError(ex, "Error en recordatorios"); }
            }
        }

        private async Task Avisar(DateTime fecha, string titulo, string plantilla, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var tareas = scope.ServiceProvider.GetRequiredService<IRepositorioTarea>(); 
            var push = scope.ServiceProvider.GetRequiredService<IPushSender>();

            var cantidad = tareas.ContarPorFecha(fecha);
            if (cantidad > 0)
                await push.SendToAllAsync(titulo, string.Format(plantilla, cantidad), "/", ct);
        }

        private static TimeZoneInfo ObtenerZona()
        {
            foreach (var id in new[] { "America/Montevideo", "Montevideo Standard Time" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
            }
            return TimeZoneInfo.Utc;
        }

    
    }
}
