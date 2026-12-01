namespace MercadoNorte;

public partial class BarraSuperior : ContentView
{
    public BarraSuperior()
    {
        InitializeComponent();
    }

    private void AbrirMenu(object? sender, EventArgs e)
    {
        if (Window?.Page is InventarioFlyout menu)
        {
            menu.IsPresented = true;
        }
    }
}
