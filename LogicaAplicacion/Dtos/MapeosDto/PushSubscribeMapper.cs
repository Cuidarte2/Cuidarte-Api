using LogicaNegocio.Entidades;


namespace LogicaAplicacion.Dtos.MapeosDto
{
    public class PushSubscribeMapper
    {
        public static PushSubscription FromDto(PushSubscribeDto dto)
        {
            return PushSubscription.Create(dto.UserId, dto.Endpoint, dto.P256dh, dto.Auth);
        }

        public static PushSubscribeDto ToDto(PushSubscription subscription)
        {
            return new PushSubscribeDto(subscription.Endpoint, subscription.P256dh, subscription.Auth);
        }
    }
}
