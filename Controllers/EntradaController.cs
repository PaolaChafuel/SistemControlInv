using SistemaControlInv.Data;
using SistemaControlInv.Models;
using System;

namespace SistemaControlInv.Controllers
{
    public class EntradaController
    {
        private AppDbContext db = new AppDbContext();

        public bool RegistrarEntrada(Entrada entrada)
        {
            // Buscar producto
            var producto = db.Productos.Find(entrada.ProductoId);

            if (producto == null)
            {
                return false; // Producto no existe
            }

            if (entrada.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a cero");
            }

            // Actualizar stock
            producto.Stock += entrada.Cantidad;

            // Registrar entrada
            entrada.FechaEntrada = DateTime.Now;

            db.Entradas.Add(entrada);
            db.Productos.Update(producto);
            db.SaveChanges();

            return true;
        }
    }
}
