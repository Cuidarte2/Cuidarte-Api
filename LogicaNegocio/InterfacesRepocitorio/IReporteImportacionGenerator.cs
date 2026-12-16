using LogicaNegocio.Entidades;
using LogicaNegocio.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesRepocitorio
{
    public interface IReporteImportacionGenerator
    {
        byte[] GenerarCsv(ImportarExcelResult resultado);
        byte[] GenerarCsvVencidas(IEnumerable<Suscripcion> vencidas);
    }   
}
