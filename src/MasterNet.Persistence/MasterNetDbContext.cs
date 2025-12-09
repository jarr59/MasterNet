using MasterNet.Domain;
using Microsoft.EntityFrameworkCore;

namespace MasterNet.Persistence
{
    public class MasterNetDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=LocalDatabase.db")
                .LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name],
                Microsoft.Extensions.Logging.LogLevel.Information)
                .EnableSensitiveDataLogging();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Curso>()
                        .ToTable("cursos");

            modelBuilder.Entity<Instructor>()
                        .ToTable("instructores");

            modelBuilder.Entity<CursoIntructor>()
                        .ToTable("curso_instructores");

            modelBuilder.Entity<Precio>()
                        .ToTable("precio");

            modelBuilder.Entity<CursoPrecio>()
                        .ToTable("curso_precio");

            modelBuilder.Entity<Calificacion>()
                        .ToTable("calificacion");

            modelBuilder.Entity<Photo>()
                        .ToTable("imagenes");

            modelBuilder.Entity<Precio>()
                .Property(b => b.PrecioActual)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Precio>()
                .Property(b => b.PrecioPromocion)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Precio>()
                .Property(b => b.Nombre)
                .HasColumnType("VARCHAR")
                .HasMaxLength(250);

            modelBuilder.Entity<Curso>()
                .HasMany(m => m.Photos)
                .WithOne(m => m.Curso)
                .HasForeignKey(m => m.CursoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Curso>()
                .HasMany(m => m.Calificaciones)
                .WithOne(m => m.Curso)
                .HasForeignKey(m => m.CursoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
