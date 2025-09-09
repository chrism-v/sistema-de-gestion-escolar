using SistemaGestionEscolar.Models.Entities;

namespace SistemaGestionEscolar.Data.Configurations
{
    public class EventoConfiguration : IEntityTypeConfiguration<Evento>
    {
        public void Configure(EntityTypeBuilder<Evento> builder)
        {
            builder.ToTable("eventos");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName("id");

            builder.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(e => e.Descripcion)
                .HasColumnName("descripcion")
                .HasColumnType("TEXT");

            builder.Property(e => e.Fecha)
                .HasColumnName("fecha")
                .HasColumnType("DATE")
                .IsRequired();

            builder.Property(e => e.HoraInicio)
                .HasColumnName("hora_inicio")
                .HasColumnType("TIME")
                .IsRequired();

            builder.Property(e => e.HoraFin)
                .HasColumnName("hora_fin")
                .HasColumnType("TIME");

            builder.Property(e => e.Lugar)
                .HasColumnName("lugar")
                .HasMaxLength(200);

            builder.Property(e => e.TipoEventoId)
                .HasColumnName("tipo_evento_id");

            builder.Property(e => e.NivelId)
                .HasColumnName("nivel_id");

            builder.Property(e => e.SeccionId)
                .HasColumnName("seccion_id");

            builder.Property(e => e.Obligatorio)
                .HasColumnName("obligatorio")
                .HasDefaultValue(false);

            builder.Property(e => e.Activo)
                .HasColumnName("activo")
                .HasDefaultValue(true);

            builder.Property(e => e.FechaCreacion)
                .HasColumnName("fecha_creacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Relaciones
            builder.HasOne(e => e.TipoEvento)
                .WithMany(te => te.Eventos)
                .HasForeignKey(e => e.TipoEventoId);

            builder.HasOne(e => e.Nivel)
                .WithMany(n => n.Eventos)
                .HasForeignKey(e => e.NivelId);

            builder.HasOne(e => e.Seccion)
                .WithMany(s => s.Eventos)
                .HasForeignKey(e => e.SeccionId);
        }
    }
}
