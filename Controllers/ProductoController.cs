using SistemaControlInv.Data;
using SistemaControlInv.Models;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControlInv.Controllers
{
    public class ProductoController
    {
        private AppDbContext db = new AppDbContext();

        public List<Producto> Listar()
        {
            return db.Productos.ToList();
        }

        public void Crear(Producto producto)
        {
            db.Productos.Add(producto);
            db.SaveChanges();
        }

        public void Actualizar(Producto producto)
        {
            var existente = db.Productos.Find(producto.ProductoId);
            if (existente != null)
            {
                existente.Nombre = producto.Nombre;
                existente.Stock = producto.Stock;
                existente.StockMinimo = producto.StockMinimo;
                existente.ProveedorId = producto.ProveedorId;
                db.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            var producto = db.Productos.Find(id);
            if (producto != null)
            {
                db.Productos.Remove(producto);
                db.SaveChanges();
            }
        }

        public List<Producto> ObtenerStockBajo()
        {
            return db.Productos
                     .Where(p => p.Stock <= p.StockMinimo)
                     .ToList();
        }
    }
}
