using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesServicios.Empresa
{
    public interface IEmpresaQuitarPlan<TEntrada, TSalida>
    {
        TSalida Ejecutar(int empresaId, TEntrada plan);
    }
}
