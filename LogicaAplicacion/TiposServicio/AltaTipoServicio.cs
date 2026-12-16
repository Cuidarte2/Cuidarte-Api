using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios.PushSuscriptions;
using LogicaNegocio.InterfazServicios;

namespace LogicaAplicacion.TiposServicio
{
	public class AltaTipoServicio : IAlta<TipoServicio>
	{
		private readonly IRepositorioTipoServicio _context;
        private readonly IPushSender _push;
        public AltaTipoServicio(IRepositorioTipoServicio context, IPushSender push)
		{
			_context = context;
            _push = push;
		}

		public TipoServicio Ejecutar(TipoServicio obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("El tipo de objeto esta vacio");
			}
			var result = _context.Add(obj);
            _push.SendToAllAsync("Nuevo tipo servicio", $"Se registró {obj.Nombre}", "/", CancellationToken.None)
          .GetAwaiter().GetResult();
            return result;
		}
	}
}
