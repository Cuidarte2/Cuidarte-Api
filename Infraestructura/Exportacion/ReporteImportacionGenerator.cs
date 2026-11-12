using LogicaNegocio.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.InterfacesRepocitorio; 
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
    }
}
