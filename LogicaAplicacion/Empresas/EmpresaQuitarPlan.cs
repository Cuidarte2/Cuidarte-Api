using LogicaAplicacion.Dtos.Empresas;
using LogicaAplicacion.Dtos.MapeosDto;
using LogicaAplicacion.Dtos.TipoPlanes;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepocitorio;
using LogicaNegocio.InterfacesServicios.Empresa;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.Empresas
{
    public class EmpresaQuitarPlan : IEmpresaQuitarPlan<int, EmpresaDto>
    {
        private readonly IRepositorioEmpresa _context;

        public EmpresaQuitarPlan(IRepositorioEmpresa context)
        {
            _context = context;
        }


        public EmpresaDto Ejecutar(int empresaId, int planId)
        {
            if (empresaId <= 0)
                throw new ArgumentException("El Id de la empresa debe ser mayor a 0", nameof(empresaId));
            if (planId <= 0)
                throw new ArgumentException("El Id del plan debe ser mayor a 0", nameof(planId));

            Empresa empresa = _context.GetById(empresaId)
                ?? throw new KeyNotFoundException("La empresa no existe");

            TipoPlan plan = empresa.Planes.FirstOrDefault(p => p.Id == planId && !p.Eliminado)
                ?? throw new KeyNotFoundException("El plan no existe o no pertenece a la empresa");

            if (empresa.Planes.Count(p => !p.Eliminado) <= 1)
                throw new DomainException("La empresa debe tener al menos un plan activo");

            plan.Eliminado = true; // baja lógica

            // Dar de baja las suscripciones de ese plan (ajustá al estado que uses)
            foreach (var s in empresa.Suscripciones.Where(s => s.PlanId == planId /* && s.Activa */))
            {
                // s.Cancelar();  o  s.Activa = false;  o  s.FechaFin = DateTime.UtcNow;
            }

            return EmpresaMapper.ToDto(_context.Update(empresa));
        }
    }
}
