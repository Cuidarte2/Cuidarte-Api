namespace LogicaNegocio.InterfacesServicios.PushSuscriptions
{
    public interface IPushSubscriptions<T>
    {
        public Task Ejecutar(string userId, T dto, CancellationToken ct);
    }
}
