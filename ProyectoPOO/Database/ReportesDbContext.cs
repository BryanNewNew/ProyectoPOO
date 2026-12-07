using Microsoft.EntityFrameworkCore;
using ProyectoPOO.Entities;


namespace ProyectoPOO.Database
{
    // Creacion de clase encargada de gestionar la conexion con la base de datos
    public class ReportesDbContext : DbContext
    {
        public ReportesDbContext(
            DbContextOptions<ReportesDbContext> options)
            : base(options)
        {
        }
        public DbSet<CategoriaEntity> Categorias => Set<CategoriaEntity>();

        public DbSet<CiudadanoEntity> Ciudadanos => Set<CiudadanoEntity>();

          public DbSet<ReporteEntity> Reportes => Set<ReporteEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacion entre Categoria y Reporte.
            modelBuilder.Entity<ReporteEntity>()
                .HasOne(r => r.Categoria)
                .WithMany(c => c.Reportes)
                .HasForeignKey(r => r.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion entre Ciudadano y Reporte.
            modelBuilder.Entity<ReporteEntity>()
                .HasOne(r => r.Ciudadano)
                .WithMany(c => c.Reportes)
                .HasForeignKey(r => r.CiudadanoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Almacenar el estado como texto en SQLite.
            modelBuilder.Entity<ReporteEntity>()
                .Property(r => r.Estado)
                .HasConversion<string>();
        }
    }
}