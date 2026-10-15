
using LogicaNegocio.ValueObject;

namespace LogicaNegocio.InterfacesServicios.Mensualidades;

public interface IImportarMensualidades
{
    Task<byte[]> Ejecutar(Stream fileStream);
}