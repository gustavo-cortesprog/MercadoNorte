# Mercado Norte

Inventario de supermercado para Windows. Abre `MercadoNorte.slnx` en Visual Studio con la carga de trabajo de .NET MAUI y el SDK de .NET 10. Ejecuta con el perfil **Windows Machine**. La aplicación crea su base SQLite local al guardar o consultar artículos.

## Uso

1. En **Añadir artículo**, escribe el nombre, selecciona la categoría e indica la cantidad y su unidad. Puedes conservar el precio en pesos mexicanos de la práctica de clase. Al guardar, la aplicación muestra el SKU asignado al artículo.
2. Abre **Menú** para consultar **Frutas y verduras**, **Lácteos** o **Carnes**. Cada tabla muestra el nombre, SKU, cantidad y precio de sus artículos.
3. **Borrar tabla** vacía la categoría abierta. **Borrar inventario**, en el menú, vacía las tres tablas. Ambas acciones piden confirmación.

## Base de clase

La aplicación adapta la práctica compartida por Haziel, `PracticaRepasoHazielCalleros`. Conserva el registro por categorías, el nombre del producto, las existencias, el precio y la identificación por SKU con prefijo de categoría. La interfaz Razor pasa a páginas XAML y un `FlyoutPage`. Las tablas se guardan en SQLite mediante `Microsoft.Data.Sqlite`. La base local inicia vacía.
