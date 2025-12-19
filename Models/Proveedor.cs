using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Proveedor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ProveedorId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; }

    [MaxLength(20)]
    public string Telefono { get; set; }

    [MaxLength(100)]
    public string Email { get; set; }

   // public ICollection<Producto> Productos { get; set; }
}

