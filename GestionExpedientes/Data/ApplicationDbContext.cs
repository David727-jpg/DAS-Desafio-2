using Microsoft.EntityFrameworkCore;
using GestionExpedientes.Models;

namespace GestionExpedientes.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Estas son las tablas que se crearán en la base de datos
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Expediente> Expedientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración para evitar que un alumno tenga la misma materia dos veces
            modelBuilder.Entity<Expediente>()
                .HasIndex(e => new { e.AlumnoId, e.MateriaId })
                .IsUnique();

            // Configuración de las relaciones
            modelBuilder.Entity<Expediente>()
                .HasOne(e => e.Alumno)
                .WithMany(a => a.Expedientes)
                .HasForeignKey(e => e.AlumnoId);

            modelBuilder.Entity<Expediente>()
                .HasOne(e => e.Materia)
                .WithMany(m => m.Expedientes)
                .HasForeignKey(e => e.MateriaId);
        }
    }
}