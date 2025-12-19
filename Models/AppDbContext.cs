using Microsoft.EntityFrameworkCore;
using SistemaControlInv.Models;
using System.Configuration;

namespace SistemaControlInv.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Entrada> Entradas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var conn = ConfigurationManager
                .ConnectionStrings["MySqlConnection"].ConnectionString;

            options.UseMySql(
                conn,
                ServerVersion.Parse("10.4.32-mariadb")
            );
        }
    }
}
