using System.Collections.ObjectModel;
using System.Net.Http.Json;
using PuntoVentaMAUI.Models;

namespace PuntoVentaMAUI
{
    public partial class CajaPage : ContentPage
    {
        private readonly HttpClient _httpClient;
        private List<Producto> _productosDisponibles = new();
        private ObservableCollection<DetalleVenta> _carrito = new();
        private decimal _totalVenta = 0;

        public CajaPage()
        {
            InitializeComponent();

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            _httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://localhost:7287/api/") };

            CarritoCollection.ItemsSource = _carrito;
        }

        // Esto hace que la lista de productos se recargue sola cada vez que entras a la pestaña de Caja
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            try
            {
                _productosDisponibles = await _httpClient.GetFromJsonAsync<List<Producto>>("Productos");
                pckProductos.ItemsSource = _productosDisponibles;
            }
            catch { }
        }

        private async void OnAgregarCarritoClicked(object sender, EventArgs e)
        {
            var productoSeleccionado = pckProductos.SelectedItem as Producto;
            if (productoSeleccionado == null)
            {
                await DisplayAlert("Aviso", "Selecciona un producto.", "OK");
                return;
            }

            if (int.TryParse(txtCantidad.Text, out int cantidad) && cantidad > 0)
            {
                if (cantidad > productoSeleccionado.Stock)
                {
                    await DisplayAlert("Sin Stock", $"Solo quedan {productoSeleccionado.Stock} unidades de {productoSeleccionado.Nombre}", "OK");
                    return;
                }

                var subtotal = cantidad * productoSeleccionado.Precio;

                _carrito.Add(new DetalleVenta
                {
                    ProductoId = productoSeleccionado.ProductoId,
                    NombreProducto = productoSeleccionado.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = productoSeleccionado.Precio,
                    SubTotal = subtotal
                });

                _totalVenta += subtotal;
                lblTotal.Text = $"Total: RD$ {_totalVenta:F2}";

                pckProductos.SelectedItem = null;
                txtCantidad.Text = "1";
            }
        }

        private async void OnCobrarClicked(object sender, EventArgs e)
        {
            if (_carrito.Count == 0)
            {
                await DisplayAlert("Aviso", "El carrito está vacío", "OK");
                return;
            }

            var nuevaVenta = new Venta
            {
                ClienteId = 1,
                MetodoPago = "Efectivo",
                Total = _totalVenta,
                DetallesVenta = _carrito.ToList()
            };

            try
            {
                // Enviamos la venta a SQL Server
                var response = await _httpClient.PostAsJsonAsync("Ventas", nuevaVenta);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Éxito", "Venta registrada y stock descontado.", "OK");
                    _carrito.Clear();
                    _totalVenta = 0;
                    lblTotal.Text = "Total: RD$ 0.00";
                    OnAppearing(); // Recargar stock visual
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo registrar la venta en la base de datos.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}