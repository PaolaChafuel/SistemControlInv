using SistemaControlInv.Data;
using SistemaControlInv.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControlInv.Controllers
{
    public class ProveedorController
    {
        private readonly AppDbContext db = new AppDbContext();

        // 🔹 LISTAR
        public List<Proveedor> Listar()
        {
            return db.Proveedores.ToList();
        }

        // 🔹 CREAR
        public void Crear(Proveedor proveedor)
        {
            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                throw new Exception("El nombre del proveedor es obligatorio");

            db.Proveedores.Add(proveedor);
            db.SaveChanges();
        }

        // 🔹 ACTUALIZAR
        public void Actualizar(Proveedor proveedor)
        {
            var proveedorDB = db.Proveedores.Find(proveedor.ProveedorId);

            if (proveedorDB == null)
                throw new Exception("Proveedor no encontrado");

            proveedorDB.Nombre = proveedor.Nombre;
            proveedorDB.Telefono = proveedor.Telefono;
            proveedorDB.Email = proveedor.Email;

            db.SaveChanges();
        }

        // 🔹 ELIMINAR
        public void Eliminar(int id)
        {
            var proveedor = db.Proveedores.Find(id);

            if (proveedor == null)
                throw new Exception("Proveedor no encontrado");

            db.Proveedores.Remove(proveedor);
            db.SaveChanges();
        }
    }
}
