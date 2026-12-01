namespace MercadoNorte;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var inventario = new InventarioSqlite(
            Path.Combine(FileSystem.AppDataDirectory, "mercado-norte.db3"));
        return new Window(new InventarioFlyout(inventario)) { Title = "Mercado Norte" };
    }
}
