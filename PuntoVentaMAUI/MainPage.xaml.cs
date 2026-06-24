using System.Net.Http.Json;
using PuntoVentaMAUI.Models;

namespace PuntoVentaMAUI
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient _httpClient;

        // NUEVO: Guardamos todos los productos en memoria para poder buscar rápido
        private List<Producto> _todosLosProductos = new();

        public MainPage()
        {
            InitializeComponent();

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            _httpClient = new HttpClient(handler);

            // Puerto de tu API (verifica que siga siendo el mismo de Swagger)
            _httpClient.BaseAddress = new Uri("https://localhost:7287/api/");
        }

        private async void OnCargarProductosClicked(object sender, EventArgs e)
        {
            await CargarDatos();
        }

        private async Task CargarDatos()
        {
            try
            {
                // Llenamos la lista desde la base de datos
                _todosLosProductos = await _httpClient.GetFromJsonAsync<List<Producto>>("Productos");
                ProductosCollection.ItemsSource = _todosLosProductos;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo conectar: {ex.Message}", "OK");
            }
        }

        private async void OnGuardarProductoClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                    string.IsNullOrWhiteSpace(txtStock.Text))
                {
                    await DisplayAlert("Aviso", "Por favor llena todos los campos.", "OK");
                    return;
                }

                var nuevoProducto = new Producto
                {
                    CategoriaId = 1,
                    Nombre = txtNombre.Text,
                    Precio = decimal.Parse(txtPrecio.Text),
                    Stock = int.Parse(txtStock.Text),
                    CodigoBarras = "GeneradoAuto",
                    Estado = true
                };

                var response = await _httpClient.PostAsJsonAsync("Productos", nuevoProducto);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Éxito", "Producto guardado correctamente en la base de datos.", "OK");

                    txtNombre.Text = string.Empty;
                    txtPrecio.Text = string.Empty;
                    txtStock.Text = string.Empty;

                    await CargarDatos();
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo guardar el producto.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error de formato", $"Revisa que el precio y el stock sean números válidos. Detalle: {ex.Message}", "OK");
            }
        }

        // NUEVO: Lógica de la barra de búsqueda
        private void OnBuscarTextChanged(object sender, TextChangedEventArgs e)
        {
            var textoBusqueda = txtBuscar.Text?.ToLower() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                // Si la barra está vacía, mostramos todo
                ProductosCollection.ItemsSource = _todosLosProductos;
            }
            else
            {
                // Filtramos la lista buscando coincidencias en el nombre
                var filtrados = _todosLosProductos.Where(p => p.Nombre.ToLower().Contains(textoBusqueda)).ToList();
                ProductosCollection.ItemsSource = filtrados;
            }
        }

        // NUEVO: Lógica para eliminar el producto
        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            // Detectamos cuál botón específico fue presionado
            var boton = sender as Button;

            // Obtenemos el producto asociado a ese botón
            var producto = boton?.BindingContext as Producto;

            if (producto != null)
            {
                // Pedimos confirmación
                bool confirmar = await DisplayAlert("Confirmar", $"¿Estás seguro de que deseas eliminar '{producto.Nombre}' del inventario?", "Sí, Eliminar", "Cancelar");

                if (confirmar)
                {
                    // Mandamos la petición DELETE a la API de SQL Server
                    var response = await _httpClient.DeleteAsync($"Productos/{producto.ProductoId}");

                    if (response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Eliminado", "El producto fue borrado con éxito.", "OK");
                        await CargarDatos();
                    }
                    else
                    {
                        await DisplayAlert("Error", "Ocurrió un problema al intentar eliminar.", "OK");
                    }
                }
            }
        }
    }
}