using Microsoft.Data.Sqlite;

namespace MercadoNorte;

public partial class InventarioFlyout : FlyoutPage
{
    private readonly InventarioSqlite inventario;
    private readonly MainPage registro;

    public InventarioFlyout(InventarioSqlite inventario)
    {
        InitializeComponent();
        this.inventario = inventario;
        registro = new MainPage(inventario);
        Detail = registro;
    }

    private void MostrarRegistro(object? sender, EventArgs e)
    {
        Detail = registro;
        IsPresented = false;
    }

    private void MostrarFrutasVerduras(object? sender, EventArgs e) => AbrirTabla(Categoria.FrutasVerduras);
    private void MostrarLacteos(object? sender, EventArgs e) => AbrirTabla(Categoria.Lacteos);
    private void MostrarCarnes(object? sender, EventArgs e) => AbrirTabla(Categoria.Carnes);

    private void AbrirTabla(Categoria categoria)
    {
        Detail = new PaginaCategoria(inventario, categoria);
        IsPresented = false;
    }

    private async void BorrarInventario(object? sender, EventArgs e)
    {
        IsPresented = false;
        var pagina = Detail;
        if (!await pagina.DisplayAlertAsync("Borrar inventario",
                "Se eliminarán los artículos de Frutas y verduras, Lácteos y Carnes.",
                "Borrar todo", "Cancelar"))
        {
            return;
        }

        try
        {
            inventario.BorrarInventario();
            if (Detail is PaginaCategoria tabla)
            {
                tabla.CargarTabla();
            }
        }
        catch (SqliteException)
        {
            await pagina.DisplayAlertAsync("No se pudo borrar", "Vuelve a intentarlo.", "Cerrar");
            return;
        }

        await pagina.DisplayAlertAsync("Inventario vacío", "Se vaciaron las tres tablas.", "Aceptar");
    }
}
