
namespace LogicaNegocio.InterfacesServicios
{
    public interface IPushSubscriptions<T>
    {
        public Task Ejecutar(string userId, T dto, CancellationToken ct);
    }
}
