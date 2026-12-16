
namespace LogicaNegocio.Entidades
{
    public static class Reloj
    {
        private static readonly TimeZoneInfo Zona = ObtenerZona();

        public static DateTime Ahora => TimeZoneInfo.ConvertTime(DateTime.UtcNow, Zona);
        public static DateOnly Hoy => DateOnly.FromDateTime(Ahora);

        private static TimeZoneInfo ObtenerZona()
        {
            foreach (var id in new[] { "America/Montevideo", "Montevideo Standard Time" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
            }
            return TimeZoneInfo.Utc;
        }
    }
}
