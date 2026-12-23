using LogicaNegocio.ValueObject.TipoPlan;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesServicios
{
    public interface IObtenerTipoPlanGeriocos<TEntrada,TSalida>
    {
        IEnumerable<TEntrada> Ejecutar(TSalida? destino);
    }
}
