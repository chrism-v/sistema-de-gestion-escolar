using SistemaGestionEscolar.Models.Entities;

namespace SistemaGestionEscolar.Data.Configurations
{
    public class AsistenciaConfiguration : IEntityTypeConfiguration<Asistencia>
    {
        public void Configure(EntityTypeBuilder<Asistencia> builder)
        {
            builder.ToTable("asistencias");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("id");

            builder.Property(a => a.EventoId)
                .HasColumnName("evento_id")
                .IsRequired();

            builder.Property(a => a.PadreId)
                .HasColumnName("padre_id")
                .IsRequired();

            builder.Property(a => a.AlumnoId)
                .HasColumnName("alumno_id")
                .IsRequired();

            builder.Property(a => a.Estado)
                .HasColumnName("estado")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(a => a.Observaciones)
                .HasColumnName("observaciones")
                .HasColumnType("TEXT");

            builder.Property(a => a.FechaRegistro)
                .HasColumnName("fecha_registro")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(a => a.RegistradoPor)
                .HasColumnName("registrado_por");

            // Relaciones
            builder.HasOne(a => a.Evento)
                .WithMany(e => e.Asistencias)
                .HasForeignKey(a => a.EventoId);

            builder.HasOne(a => a.Padre)
                .WithMany(p => p.Asistencias)
                .HasForeignKey(a => a.PadreId);

            builder.HasOne(a => a.Alumno)
                .WithMany(al => al.Asistencias)
                .HasForeignKey(a => a.AlumnoId);

            builder.HasOne(a => a.RegistradoPorUsuario)
                .WithMany(u => u.AsistenciasRegistradas)
                .HasForeignKey(a => a.RegistradoPor);
        }
    }
}
