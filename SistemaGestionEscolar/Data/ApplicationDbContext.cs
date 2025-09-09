using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Data.Configurations;
using SistemaGestionEscolar.Models.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SistemaGestionEscolar.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<NivelEducativo> NivelesEducativos { get; set; }
        public DbSet<Seccion> Secciones { get; set; }
        public DbSet<Padre> Padres { get; set; }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<PadreAlumno> PadreAlumnos { get; set; }
        public DbSet<AnoAcademico> AnosAcademicos { get; set; }
        public DbSet<HistorialAcademico> HistorialesAcademicos { get; set; }
        public DbSet<TipoEvento> TiposEventos { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<BitacoraSesion> BitacoraSesiones { get; set; }
        public DbSet<BitacoraConsulta> BitacoraConsultas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplicar configuraciones
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
            modelBuilder.ApplyConfiguration(new PadreConfiguration());
            modelBuilder.ApplyConfiguration(new AlumnoConfiguration());
            modelBuilder.ApplyConfiguration(new EventoConfiguration());
            modelBuilder.ApplyConfiguration(new AsistenciaConfiguration());

            // Configuraciones adicionales
            ConfigureIndexes(modelBuilder);
            ConfigureConstraints(modelBuilder);
            SeedData(modelBuilder);
        }

        private void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            // Índices para mejorar rendimiento
            modelBuilder.Entity<Padre>()
                .HasIndex(p => p.Dui)
                .IsUnique()
                .HasDatabaseName("IX_Padres_Dui");

            modelBuilder.Entity<Alumno>()
                .HasIndex(a => a.Carnet)
                .IsUnique()
                .HasDatabaseName("IX_Alumnos_Carnet");

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario)
                .IsUnique()
                .HasDatabaseName("IX_Usuarios_NombreUsuario");

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_Usuarios_Email");

            modelBuilder.Entity<Evento>()
                .HasIndex(e => e.Fecha)
                .HasDatabaseName("IX_Eventos_Fecha");

            modelBuilder.Entity<Asistencia>()
                .HasIndex(a => new { a.EventoId, a.PadreId, a.AlumnoId })
                .IsUnique()
                .HasDatabaseName("IX_Asistencias_Unique");

            modelBuilder.Entity<PadreAlumno>()
                .HasIndex(pa => new { pa.PadreId, pa.AlumnoId })
                .IsUnique()
                .HasDatabaseName("IX_PadreAlumno_Unique");

            modelBuilder.Entity<HistorialAcademico>()
                .HasIndex(ha => new { ha.AlumnoId, ha.AnoAcademicoId })
                .IsUnique()
                .HasDatabaseName("IX_HistorialAcademico_Unique");
        }

        private void ConfigureConstraints(ModelBuilder modelBuilder)
        {
            // Configurar eliminación en cascada
            modelBuilder.Entity<Asistencia>()
                .HasOne(a => a.Evento)
                .WithMany(e => e.Asistencias)
                .HasForeignKey(a => a.EventoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PadreAlumno>()
                .HasOne(pa => pa.Padre)
                .WithMany(p => p.PadreAlumnos)
                .HasForeignKey(pa => pa.PadreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PadreAlumno>()
                .HasOne(pa => pa.Alumno)
                .WithMany(a => a.PadreAlumnos)
                .HasForeignKey(pa => pa.AlumnoId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Datos iniciales para niveles educativos
            modelBuilder.Entity<NivelEducativo>().HasData(
                new NivelEducativo { Id = 1, Nombre = "Parvularia", Descripcion = "Educación inicial 4-6 años", Activo = true },
                new NivelEducativo { Id = 2, Nombre = "Primer Ciclo", Descripcion = "1° a 3° grado", Activo = true },
                new NivelEducativo { Id = 3, Nombre = "Segundo Ciclo", Descripcion = "4° a 6° grado", Activo = true },
                new NivelEducativo { Id = 4, Nombre = "Tercer Ciclo", Descripcion = "7° a 9° grado", Activo = true },
                new NivelEducativo { Id = 5, Nombre = "Bachillerato", Descripcion = "1° y 2° año de bachillerato", Activo = true }
            );

            // Datos iniciales para secciones
            modelBuilder.Entity<Seccion>().HasData(
                new Seccion { Id = 1, NivelId = 1, Nombre = "A", Descripcion = "Sección A - Parvularia", Activo = true },
                new Seccion { Id = 2, NivelId = 1, Nombre = "B", Descripcion = "Sección B - Parvularia", Activo = true },
                new Seccion { Id = 3, NivelId = 2, Nombre = "A", Descripcion = "Sección A - Primer Ciclo", Activo = true },
                new Seccion { Id = 4, NivelId = 2, Nombre = "B", Descripcion = "Sección B - Primer Ciclo", Activo = true },
                new Seccion { Id = 5, NivelId = 3, Nombre = "A", Descripcion = "Sección A - Segundo Ciclo", Activo = true },
                new Seccion { Id = 6, NivelId = 3, Nombre = "B", Descripcion = "Sección B - Segundo Ciclo", Activo = true },
                new Seccion { Id = 7, NivelId = 4, Nombre = "A", Descripcion = "Sección A - Tercer Ciclo", Activo = true },
                new Seccion { Id = 8, NivelId = 4, Nombre = "B", Descripcion = "Sección B - Tercer Ciclo", Activo = true },
                new Seccion { Id = 9, NivelId = 5, Nombre = "A", Descripcion = "Sección A - Bachillerato", Activo = true },
                new Seccion { Id = 10, NivelId = 5, Nombre = "B", Descripcion = "Sección B - Bachillerato", Activo = true }
            );

            // Datos iniciales para tipos de eventos
            modelBuilder.Entity<TipoEvento>().HasData(
                new TipoEvento { Id = 1, Nombre = "Reunión de Padres", Descripcion = "Reuniones informativas con padres de familia", Activo = true },
                new TipoEvento { Id = 2, Nombre = "Entrega de Notas", Descripcion = "Entrega de calificaciones por período", Activo = true },
                new TipoEvento { Id = 3, Nombre = "Actividad Cultural", Descripcion = "Eventos culturales y festivales", Activo = true },
                new TipoEvento { Id = 4, Nombre = "Actividad Deportiva", Descripcion = "Competencias y eventos deportivos", Activo = true },
                new TipoEvento { Id = 5, Nombre = "Capacitación", Descripcion = "Talleres y capacitaciones para padres", Activo = true },
                new TipoEvento { Id = 6, Nombre = "Graduación", Descripcion = "Ceremonias de graduación", Activo = true }
            );

            // Datos iniciales para años académicos
            modelBuilder.Entity<AnoAcademico>().HasData(
                new AnoAcademico { Id = 1, Ano = 2024, FechaInicio = new DateTime(2024, 1, 15), FechaFin = new DateTime(2024, 11, 30), Activo = false },
                new AnoAcademico { Id = 2, Ano = 2025, FechaInicio = new DateTime(2025, 1, 15), FechaFin = new DateTime(2025, 11, 30), Activo = true }
            );

            // Usuario administrador por defecto
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    NombreUsuario = "admin",
                    Email = "admin@escuela.edu",
                    PasswordHash = "$2a$11$N9qo8uLOickgx2ZMRZoMye/hHO4K.VfJnuAEI/.kpEZ6j7FdYKFZG", // admin123
                    Rol = "Administrador",
                    Activo = true,
                    FechaCreacion = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                },
                new Usuario
                {
                    Id = 2,
                    NombreUsuario = "secretaria",
                    Email = "secretaria@escuela.edu",
                    PasswordHash = "$2a$11$N9qo8uLOickgx2ZMRZoMye/hHO4K.VfJnuAEI/.kpEZ6j7FdYKFZG", // user123
                    Rol = "Usuario",
                    Activo = true,
                    FechaCreacion = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                }
            );
        }
    }
}
