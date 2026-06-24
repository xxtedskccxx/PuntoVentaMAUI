namespace PuntoVentaMAUI.Models
{
    public class Venta
    {
        public int? ClienteId { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
        public List<DetalleVenta> DetallesVenta { get; set; } = new();
    }

    public class DetalleVenta
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } // Solo para mostrar en la pantalla
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
    }
}