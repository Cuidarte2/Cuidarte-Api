using LogicaNegocio.IntefacesDominio;
using LogicaNegocio.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Entidades
{
	public class Empresa : IEntity
	{
		public int Id { get; set; }
		public string Nombre { get; set; }

		public Telefono TelefonoContacto { get; set; }
        public ICollection<TipoPlan> Planes { get; set; } = new List<TipoPlan>();
        public int? SuscripcionId { get; set; }
		public ICollection<Suscripcion>? Suscripciones { get; set; } = new List<Suscripcion>();
        public bool Eliminado { get; set; }

		public Empresa() { }

		public Empresa(int id, string nombre, TipoPlan plan, string telefonoContacto)
		{
			Id = id;
			Nombre = nombre;
			Planes.Add(plan);
			this.Eliminado = false;
			this.TelefonoContacto = new Telefono(telefonoContacto);
		}
		public Empresa(int id, string nombre, string telefonoContacto)
		{
			Id = id;
			Nombre = nombre;
			this.Eliminado = false;
			this.TelefonoContacto = new Telefono(telefonoContacto);
		}

		public Empresa(int id, string nombre, string telefonoContacto, Suscripcion suscripcion)
		{
			Id = id;
			Nombre = nombre;
			this.Eliminado = false;
			this.TelefonoContacto = new Telefono(telefonoContacto);
			this.Suscripciones.Add(suscripcion);
		}

        public void Update(Empresa empresa)
        {
            if (empresa == null) throw new ArgumentNullException(nameof(empresa), "El objeto no puede ser nulo.");
            if (string.IsNullOrWhiteSpace(empresa.Nombre)) throw new ArgumentException("El nombre de la empresa no puede estar vacío.", nameof(empresa.Nombre));

            this.Nombre = empresa.Nombre;
            this.TelefonoContacto = empresa.TelefonoContacto;
        }
        public void AgregarPlan(TipoPlan plan)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            Planes.Add(plan);
        }

        public void QuitarPlan(int planId)
        {
            var plan = Planes.FirstOrDefault(p => p.Id == planId)
                ?? throw new InvalidOperationException("El plan no pertenece a la empresa.");
            plan.Eliminado = true;
        }
    }

}
