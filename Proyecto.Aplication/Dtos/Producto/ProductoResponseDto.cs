namespace Proyecto.Aplication.Dtos.Producto
{
    public class ProductoResponseDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Codigo { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public int MarcaId { get; set; }

        public decimal PrecioCosto { get; set; }

        public decimal PrecioVenta { get; set; }

        public bool Activo { get; set; }
    }
}
