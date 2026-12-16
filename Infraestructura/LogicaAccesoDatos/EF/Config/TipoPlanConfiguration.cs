using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.LogicaAccesoDatos.EF.Config
{
	internal class TipoPlanConfiguration : IEntityTypeConfiguration<TipoPlan>
	{
		public void Configure(EntityTypeBuilder<TipoPlan> builder)
		{
			builder.ToTable("Planes");
			builder.HasKey(p => p.Id);

			builder.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
			builder.Property(p => p.Precio).IsRequired().HasColumnType("decimal(18,2)");

            builder.HasOne(p => p.Empresa)
           .WithMany(e => e.Planes)          // ICollection<TipoPlan> Planes en Empresa
           .HasForeignKey(p => p.EmpresaId)
           .OnDelete(DeleteBehavior.Restrict);

            // Relación Plan → Suscripciones
            builder.HasMany(p => p.Suscripciones)
				   .WithOne(s => s.Plan)
				   .HasForeignKey(s => s.PlanId);

			builder.Property(p => p.Destino).IsRequired();

            // Planes genéricos: una sola fila por combinación
            builder.HasIndex(p => new { p.TipoAfiliacion, p.RangoEdad, p.HorasDiarias, p.Modalidad })
           .IsUnique()
           .HasFilter("\"EmpresaId\" IS NULL AND \"TipoAfiliacion\" IS NOT NULL AND NOT \"Eliminado\"")
           .HasDatabaseName("UX_Plan_Simulador_Generico");

            // Convenios: una sola fila por combinación y empresa
            builder.HasIndex(p => new { p.EmpresaId, p.TipoAfiliacion, p.RangoEdad, p.HorasDiarias, p.Modalidad })
                   .IsUnique()
                   .HasFilter("\"EmpresaId\" IS NOT NULL AND \"TipoAfiliacion\" IS NOT NULL AND NOT \"Eliminado\"")
                   .HasDatabaseName("UX_Plan_Simulador_Convenio");
        }
    }
}



