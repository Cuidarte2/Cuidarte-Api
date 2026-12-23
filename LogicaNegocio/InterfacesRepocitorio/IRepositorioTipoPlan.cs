using LogicaNegocio.Entidades;
using LogicaNegocio.InterfazRepositorio;
using LogicaNegocio.ValueObject.TipoPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesRepocitorio
{
	public interface IRepositorioTipoPlan : IRepositorio<TipoPlan>
	{
        IEnumerable<TipoPlan> GetGenericos(PlanDestino? destino = null);
    }
}
