using LogicaAplicacion.Dtos.Clientes;
using LogicaAplicacion.Dtos.Suscripciones;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios;
using LogicaNegocio.InterfacesServicios.Mensualidades;
using LogicaNegocio.ValueObject;

public class ImportarMensualidades : IImportarMensualidades
{
    private readonly ILectorExcel _lector;
    private readonly IRepositorioMensualidad _contextMensualidad;
    private readonly IRepositorioCliente _contextCliente;
    private readonly IReporteImportacionGenerator _reporteGenerator;
    
    private readonly IPagarMensualidades<SuscripcionDto> _pagarMensualidades;
    private static readonly string[] ColumnasEsperadas = { "Fecha", "Concepto", "Nro. Trxs","Tipo Trxs", "Egresos","Ingresos","Disponible" };

    public ImportarMensualidades(ILectorExcel lector, IRepositorioMensualidad contextMensualidad, IRepositorioCliente contextCliente, IReporteImportacionGenerator reporteGenerator, IPagarMensualidades<SuscripcionDto> pagarMensualidades)
    {
        _lector = lector;
        _contextMensualidad = contextMensualidad;
        _contextCliente = contextCliente;
        _reporteGenerator = reporteGenerator;
        _pagarMensualidades = pagarMensualidades;
    }

    public async Task<byte[]> Ejecutar(Stream fileStream)
    {
        var resultado = new ImportarExcelResult();
        var filas = _lector.Ejecutar(fileStream, ColumnasEsperadas);
        IEnumerable<Cliente> clientesEncontrados;

        foreach (var fila in filas)
        {
            try
            {
                var mensualidad = MensualidadImportada.DesdeFila(fila);
                if (!mensualidad.EsCobro)
                    continue;
                clientesEncontrados = BuscarCliente(mensualidad);

                if (!clientesEncontrados.Any())
                {
                    resultado.FilasConError++;
                    resultado.Errores.Add($"Cliente no encontrado: {mensualidad.TipoTrxs}");
                    continue;
                }

                if (clientesEncontrados.Count() > 1)
                {
                    resultado.FilasConError++;
                    resultado.Errores.Add($"Múltiples clientes coinciden con: {mensualidad.TipoTrxs}");
                    continue;
                }
                Cliente c=  _contextCliente.GetById(clientesEncontrados.First().Id);
                _pagarMensualidades.Ejecutar(c.Suscripcion.Id,c.Id);
                resultado.FilasProcesadas++;
                resultado.Procesadas.Add($"Fila procesada: {mensualidad.TipoTrxs} para cliente {clientesEncontrados.First().NombreCompleto}");
            }
            catch (Exception ex)
            {
                resultado.FilasConError++;
                resultado.Errores.Add($"Fila con error: {ex.Message}");
            }
        }
        var csvBytes = _reporteGenerator.GenerarCsv(resultado);

        return csvBytes;
    }

    private IEnumerable<Cliente> BuscarCliente(MensualidadImportada m)
    {
        var (tipo, valor) = IdentificadorImportado.Clasificar(m.NumeroOCi);

        // 1º: CI válida
        if (tipo == TipoIdentificador.Ci)
        {
            var porCi = _contextCliente.GetByCi(valor).ToList();
            if (porCi.Count > 0) return porCi;
        }

        // 2º: nombre + apellido, y el teléfono desempata si hay homónimos
        if (!string.IsNullOrWhiteSpace(m.Nombre) && !string.IsNullOrWhiteSpace(m.Apellido))
        {
            var porNombre = _contextCliente.GetByNombreYApellido(m.Nombre, m.Apellido).ToList();

            if (porNombre.Count > 1 && valor.Length >= 8)
            {
                var ultimos = valor[^8..];
                var porTelefono = porNombre
                    .Where(c => Ultimos8(c.Telefono.Value) == ultimos
                             || Ultimos8(c.Celular.Value) == ultimos)
                    .ToList();

                if (porTelefono.Count > 0) return porTelefono;
            }

            return porNombre;
        }

        return Enumerable.Empty<Cliente>();
    }

    private static string Ultimos8(string? s)
    {
        var d = new string((s ?? "").Where(char.IsDigit).ToArray());
        return d.Length >= 8 ? d[^8..] : d;
    }

}