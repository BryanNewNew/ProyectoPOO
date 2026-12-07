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
    }
}