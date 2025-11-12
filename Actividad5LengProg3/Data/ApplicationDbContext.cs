using Microsoft.EntityFrameworkCore;
using Actividad5LengProg3.Models;

namespace Actividad5LengProg3.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<Recinto> Recintos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure unique constraint for Matricula
            modelBuilder.Entity<Estudiante>()
                .HasIndex(e => e.Matricula)
                .IsUnique();

            // Seed initial data for Carreras
            modelBuilder.Entity<Carrera>().HasData(
                new Carrera { Id = 1, Nombre = "Ingeniería de Software" },
                new Carrera { Id = 2, Nombre = "Medicina" },
                new Carrera { Id = 3, Nombre = "Derecho" },
                new Carrera { Id = 4, Nombre = "Psicología" }
            );

            // Seed initial data for Recintos
            modelBuilder.Entity<Recinto>().HasData(
                new Recinto { Id = 1, Nombre = "Santo Domingo" },
                new Recinto { Id = 2, Nombre = "Santiago" },
                new Recinto { Id = 3, Nombre = "La Romana" }
            );
        }
    }
}
