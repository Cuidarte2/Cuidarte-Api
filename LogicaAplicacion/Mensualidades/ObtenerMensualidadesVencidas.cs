using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios.Mensualidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.Mensualidades
{
    public class ObtenerMensualidadesVencidas : IObtenerMensualidadesVencidas
    {
        private readonly IReporteImportacionGenerator _reporteGenerator;
        private readonly IRepositorioMensualidad _repositorioMensualidad;

        public ObtenerMensualidadesVencidas(IReporteImportacionGenerator reporteGenerator,IRepositorioMensualidad repositorioMensualidad)
        {
            _reporteGenerator = reporteGenerator;
            _repositorioMensualidad = repositorioMensualidad;
        }

        public byte[] Ejecutar()
        {
            IEnumerable<Suscripcion> vencidas = _repositorioMensualidad.GetSuscripcionesVencidas(Reloj.Hoy);
            return _reporteGenerator.GenerarCsvVencidas(vencidas);
        }

    }
}
