using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepocitorio; 
using LogicaNegocio.ValueObject;
using System.Text;
namespace Infraestructura.Exportacion
{
    public  class ReporteImportacionGenerator : IReporteImportacionGenerator
    {
        public byte[] GenerarCsv(ImportarExcelResult resultado)
        {
            var sb = new StringBuilder();

            sb.AppendLine("Errores");

            foreach (var c in resultado.Errores)
            {
                sb.AppendLine(c);
            }
            sb.AppendLine("Clientes procesados correctamente");
            foreach(var c in resultado.Procesadas)
            {
                sb.AppendLine(c);
            }
 
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public byte[] GenerarCsvVencidas(IEnumerable<Suscripcion> vencidas)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Cliente;CI;Celular;Plan;Monto;Vencida desde;Dias de atraso");

            var hoy = Reloj.Hoy;
            foreach (var s in vencidas)
            {
                foreach (var c in s.Clientes)
                {
                    var dias = hoy.DayNumber - s.ProximoCobro.DayNumber;
                    sb.AppendLine($"{c.NombreCompleto.Nombre} {c.NombreCompleto.Apellido};{c.CI};{c.Celular};{s.Plan.Nombre};{s.Plan.Precio};{s.ProximoCobro:yyyy-MM-dd};{dias}");
                }
            }

            // BOM para que Excel abra bien las tildes
            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }
    }
}
