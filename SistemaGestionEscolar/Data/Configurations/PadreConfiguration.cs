using SistemaGestionEscolar.Models.Entities;

namespace SistemaGestionEscolar.Data.Configurations
{
    public class PadreConfiguration : IEntityTypeConfiguration<Padre>
    {
        public void Configure(EntityTypeBuilder<Padre> builder)
        {
            builder.ToTable("padres");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).HasColumnName("id");

            builder.Property(p => p.Nombres)
                .HasColumnName("nombres")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.Apellidos)
                .HasColumnName("apellidos")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.Dui)
                .HasColumnName("dui")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(p => p.Telefono)
                .HasColumnName("telefono")
                .HasMaxLength(15);

            builder.Property(p => p.Email)
                .HasColumnName("email")
                .HasMaxLength(100);

            builder.Property(p => p.Direccion)
                .HasColumnName("direccion")
                .HasColumnType("TEXT");

            builder.Property(p => p.Activo)
                .HasColumnName("activo")
                .HasDefaultValue(true);

            builder.Property(p => p.FechaRegistro)
                .HasColumnName("fecha_registro")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(p => p.FechaActualizacion)
                .HasColumnName("fecha_actualizacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
        }
    }
}
