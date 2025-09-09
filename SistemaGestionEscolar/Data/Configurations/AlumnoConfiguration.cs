using SistemaGestionEscolar.Models.Entities;

namespace SistemaGestionEscolar.Data.Configurations
{
    public class AlumnoConfiguration : IEntityTypeConfiguration<Alumno>
    {
        public void Configure(EntityTypeBuilder<Alumno> builder)
        {
            builder.ToTable("alumnos");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("id");

            builder.Property(a => a.Carnet)
                .HasColumnName("carnet")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(a => a.Nombres)
                .HasColumnName("nombres")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(a => a.Apellidos)
                .HasColumnName("apellidos")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(a => a.FechaNacimiento)
                .HasColumnName("fecha_nacimiento")
                .HasColumnType("DATE")
                .IsRequired();

            builder.Property(a => a.NivelId)
                .HasColumnName("nivel_id")
                .IsRequired();

            builder.Property(a => a.SeccionId)
                .HasColumnName("seccion_id")
                .IsRequired();

            builder.Property(a => a.Activo)
                .HasColumnName("activo")
                .HasDefaultValue(true);

            builder.Property(a => a.FechaRegistro)
                .HasColumnName("fecha_registro")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(a => a.FechaActualizacion)
                .HasColumnName("fecha_actualizacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

            // Relaciones
            builder.HasOne(a => a.Nivel)
                .WithMany(n => n.Alumnos)
                .HasForeignKey(a => a.NivelId);

            builder.HasOne(a => a.Seccion)
                .WithMany(s => s.Alumnos)
                .HasForeignKey(a => a.SeccionId);
        }
    }
}
