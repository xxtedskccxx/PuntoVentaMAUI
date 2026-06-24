namespace PuntoVentaMAUI.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public int? CategoriaId { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string CodigoBarras { get; set; }
        public bool? Estado { get; set; }
    }
}