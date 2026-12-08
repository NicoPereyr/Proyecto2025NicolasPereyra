using System.ComponentModel.DataAnnotations;

namespace Proyecto.Aplication.Dtos.Producto
{
    public class ProductoRequestDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Codigo { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public int MarcaId { get; set; }

        public decimal PrecioCosto { get; set; }

        public decimal PrecioVenta { get; set; }

        public bool Activo { get; set; } = true;
    }
}
