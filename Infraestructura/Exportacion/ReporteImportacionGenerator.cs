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

            sb.AppendLine("Fecha,Concepto,Nro. Trxs,Tipo Trxs,Egresos,Ingesos,Disponible");

            foreach (var c in resultado.Errores)
            {
                sb.AppendLine(c);
            }
 
            return Encoding.UTF8.GetBytes(sb.ToString());
        }
    }
}
