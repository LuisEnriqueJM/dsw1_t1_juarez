using dsw1_t1_juarez.Models;
using Microsoft.EntityFrameworkCore;

namespace dsw1_t1_juarez.Data
{
    // Con DBContext se crea el contexto de la base de datos (interaccionamos con la BD)
    public class AcademiaContext : DbContext
    {
        // Constructor que recibe las opciones de configuración del contexto
        public AcademiaContext(DbContextOptions<AcademiaContext> options)
            : base(options)
        {
        }

        // Definición de las tablas en la base de datos
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<NivelAcademico> NivelesAcademicos { get; set; }

        // Configuración de las relaciones entre las entidades
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar la relación uno a muchos entre NivelAcademico y Curso
            modelBuilder.Entity<Curso>()
                .HasOne(c => c.NivelAcademico)
                .WithMany(n => n.Cursos)
                .HasForeignKey(c => c.NivelAcademicoId);
        }
    }
}
