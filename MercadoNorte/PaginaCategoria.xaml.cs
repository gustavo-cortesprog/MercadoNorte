using Microsoft.Data.Sqlite;

namespace MercadoNorte;

public partial class PaginaCategoria : ContentPage
{
    private readonly InventarioSqlite inventario;
    private readonly Categoria categoria;

    public PaginaCategoria(InventarioSqlite inventario, Categoria categoria)
    {
        InitializeComponent();
        this.inventario = inventario;
        this.categoria = categoria;
        Title = TituloCategoria.Text = categoria.Nombre();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarTabla();
    }

    public void CargarTabla()
    {
        try
        {
            var articulos = inventario.Obtener(categoria);
            TituloTablaVacia.Text = "Todavía no hay artículos";
            DetalleTablaVacia.Text = "Los artículos que guardes en esta categoría aparecerán aquí.";
            Conteo.Text = articulos.Count == 1 ? "1 artículo" : $"{articulos.Count} artículos";
            TablaArticulos.ItemsSource = articulos;
        }
        catch (SqliteException)
        {
            TituloTablaVacia.Text = "No se pudo cargar la tabla";
            DetalleTablaVacia.Text = "Vuelve a abrir la categoría para intentarlo de nuevo.";
            Conteo.Text = "Sin datos";
            TablaArticulos.ItemsSource = Array.Empty<Producto>();
        }
    }

    private async void BorrarTabla(object? sender, EventArgs e)
    {
        BotonBorrar.IsEnabled = false;
        try
        {
            if (await DisplayAlertAsync("Borrar tabla",
                    $"Se eliminarán todos los artículos de {categoria.Nombre()}.",
                    "Borrar tabla", "Cancelar"))
            {
                inventario.BorrarTabla(categoria);
                CargarTabla();
            }
        }
        catch (SqliteException)
        {
            await DisplayAlertAsync("No se pudo borrar", "Vuelve a intentarlo.", "Cerrar");
        }
        finally
        {
            BotonBorrar.IsEnabled = true;
        }
    }
}
