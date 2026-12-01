using System.Globalization;
using Microsoft.Data.Sqlite;

namespace MercadoNorte;

public partial class MainPage : ContentPage
{
    private readonly InventarioSqlite inventario;
    private readonly Categoria[] categorias = Enum.GetValues<Categoria>();

    public MainPage(InventarioSqlite inventario)
    {
        InitializeComponent();
        this.inventario = inventario;
        SelectorCategoria.ItemsSource = categorias.Select(categoria => categoria.Nombre()).ToArray();
        Unidad.ItemsSource = new[] { "pzas", "kg", "L" };
        Unidad.SelectedIndex = 0;
    }

    private async void GuardarArticulo(object? sender, EventArgs e)
    {
        MensajeGuardado.IsVisible = false;
        var nombre = Nombre.Text?.Trim() ?? "";
        if (nombre.Length == 0)
        {
            await DisplayAlertAsync("Falta el nombre", "Escribe el nombre del artículo.", "Entendido");
            Nombre.Focus();
            return;
        }

        if (SelectorCategoria.SelectedIndex < 0)
        {
            await DisplayAlertAsync("Falta la categoría", "Selecciona una categoría del listado.", "Entendido");
            SelectorCategoria.Focus();
            return;
        }

        if (!LeerDecimal(Cantidad.Text, out var cantidad) || decimal.Round(cantidad, 3) != cantidad)
        {
            await DisplayAlertAsync("Revisa la cantidad",
                "Escribe un número desde cero y con hasta tres decimales.", "Entendido");
            Cantidad.Focus();
            return;
        }

        if (Unidad.SelectedItem is not string unidad)
        {
            await DisplayAlertAsync("Falta la unidad", "Selecciona la unidad de medida.", "Entendido");
            return;
        }

        decimal? precio = null;
        if (!string.IsNullOrWhiteSpace(Precio.Text))
        {
            if (!LeerDecimal(Precio.Text, out var valor) || valor is < 0.01m or > 99999999.99m
                || decimal.Round(valor, 2) != valor)
            {
                await DisplayAlertAsync("Revisa el precio",
                    "Escribe un precio desde $0.01 y con hasta dos decimales.", "Entendido");
                Precio.Focus();
                return;
            }
            precio = valor;
        }

        var categoria = categorias[SelectorCategoria.SelectedIndex];
        string sku;
        try
        {
            sku = inventario.Agregar(categoria, nombre, cantidad, unidad, precio);
        }
        catch (SqliteException)
        {
            await DisplayAlertAsync("No se pudo guardar", "Revisa si el almacenamiento está disponible e inténtalo de nuevo.", "Cerrar");
            return;
        }

        Nombre.Text = "";
        Cantidad.Text = "";
        Precio.Text = "";
        MensajeGuardado.Text = $"Se guardó «{nombre}» en {categoria.Nombre()} con el SKU {sku}.";
        MensajeGuardado.IsVisible = true;
        SemanticScreenReader.Default.Announce(MensajeGuardado.Text);
        Nombre.Focus();
    }

    // Se aceptan punto y coma decimal, sin separadores de miles.
    private static bool LeerDecimal(string? texto, out decimal valor) =>
        decimal.TryParse(texto?.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out valor);
}
