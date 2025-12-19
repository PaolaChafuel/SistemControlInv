using System;
using System.ComponentModel.DataAnnotations;

namespace SistemaControlInv.Models
{
    public class Entrada
    {
        [Key]
        public int EntradaId { get; set; }

        public int ProductoId { get; set; }
        public Producto Producto { get; set; }

        public DateTime FechaEntrada { get; set; }
        public int Cantidad { get; set; }
    }
}
