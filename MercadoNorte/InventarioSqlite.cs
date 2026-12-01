using System.Globalization;
using Microsoft.Data.Sqlite;

namespace MercadoNorte;

public enum Categoria
{
    FrutasVerduras,
    Lacteos,
    Carnes
}

public static class Categorias
{
    public static string Nombre(this Categoria categoria) => Definicion(categoria).Nombre;

    internal static (string Nombre, string Tabla, string Prefijo) Definicion(Categoria categoria) =>
        categoria switch
        {
            Categoria.FrutasVerduras => ("Frutas y verduras", "FrutasVerduras", "FYV"),
            Categoria.Lacteos => ("Lácteos", "Lacteos", "LAC"),
            Categoria.Carnes => ("Carnes", "Carnes", "CAR"),
            _ => throw new ArgumentOutOfRangeException(nameof(categoria))
        };
}

public sealed record Producto(string SKU, string Nombre, decimal Existencia, string Unidad, decimal? Precio)
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-MX");

    public string ExistenciaConUnidad => $"{Existencia.ToString("0.###", Cultura)} {Unidad}";

    public string PrecioMostrado => Precio?.ToString("C2", Cultura) ?? "—";
}

public sealed class InventarioSqlite
{
    private readonly string cadenaConexion;
    private readonly object bloqueoEsquema = new();
    private bool esquemaCreado;

    public InventarioSqlite(string ruta)
    {
        cadenaConexion = new SqliteConnectionStringBuilder { DataSource = ruta }.ToString();
    }

    public string Agregar(Categoria categoria, string nombre, decimal existencia, string unidad, decimal? precio)
    {
        var (_, tabla, prefijo) = Categorias.Definicion(categoria);
        using var conexion = AbrirConexion();
        using var comando = conexion.CreateCommand();
        comando.CommandText = $"""
            INSERT INTO [{tabla}] (Nombre_Producto, Existencias, Unidad, Precio)
            VALUES ($nombre, $existencias, $unidad, $precio)
            RETURNING ID;
            """;
        comando.Parameters.AddWithValue("$nombre", nombre);
        comando.Parameters.AddWithValue("$existencias", existencia.ToString(CultureInfo.InvariantCulture));
        comando.Parameters.AddWithValue("$unidad", unidad);
        var precioTexto = precio?.ToString(CultureInfo.InvariantCulture);
        comando.Parameters.AddWithValue("$precio", (object?)precioTexto ?? DBNull.Value);
        return FormarSku(prefijo, (long)comando.ExecuteScalar()!);
    }

    public List<Producto> Obtener(Categoria categoria)
    {
        var (_, tabla, prefijo) = Categorias.Definicion(categoria);
        using var conexion = AbrirConexion();
        using var comando = conexion.CreateCommand();
        comando.CommandText = $"""
            SELECT ID, Nombre_Producto, Existencias, Unidad, Precio
            FROM [{tabla}] ORDER BY ID DESC;
            """;
        using var lector = comando.ExecuteReader();
        var productos = new List<Producto>();
        while (lector.Read())
        {
            productos.Add(new Producto(FormarSku(prefijo, lector.GetInt64(0)), lector.GetString(1),
                decimal.Parse(lector.GetString(2), CultureInfo.InvariantCulture), lector.GetString(3),
                lector.IsDBNull(4) ? null : decimal.Parse(lector.GetString(4), CultureInfo.InvariantCulture)));
        }
        return productos;
    }

    public void BorrarTabla(Categoria categoria)
    {
        var (_, tabla, _) = Categorias.Definicion(categoria);
        using var conexion = AbrirConexion();
        using var comando = conexion.CreateCommand();
        comando.CommandText = $"DELETE FROM [{tabla}];";
        comando.ExecuteNonQuery();
    }

    public void BorrarInventario()
    {
        using var conexion = AbrirConexion();
        using var transaccion = conexion.BeginTransaction();
        foreach (var categoria in Enum.GetValues<Categoria>())
        {
            var (_, tabla, _) = Categorias.Definicion(categoria);
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = $"DELETE FROM [{tabla}];";
            comando.ExecuteNonQuery();
        }
        transaccion.Commit();
    }

    private SqliteConnection AbrirConexion()
    {
        var conexion = new SqliteConnection(cadenaConexion);
        try
        {
            conexion.Open();
            CrearTablas(conexion);
            return conexion;
        }
        catch
        {
            conexion.Dispose();
            throw;
        }
    }

    private void CrearTablas(SqliteConnection conexion)
    {
        lock (bloqueoEsquema)
        {
            if (esquemaCreado)
            {
                return;
            }

            using var transaccion = conexion.BeginTransaction();
            foreach (var categoria in Enum.GetValues<Categoria>())
            {
                // Los nombres de tabla salen del catálogo fijo, nunca del formulario.
                var (_, tabla, _) = Categorias.Definicion(categoria);
                using var comando = conexion.CreateCommand();
                comando.Transaction = transaccion;
                comando.CommandText = $"""
                    CREATE TABLE IF NOT EXISTS [{tabla}] (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre_Producto TEXT NOT NULL,
                        Existencias TEXT NOT NULL,
                        Unidad TEXT NOT NULL,
                        Precio TEXT
                    );
                    """;
                comando.ExecuteNonQuery();
            }
            transaccion.Commit();
            esquemaCreado = true;
        }
    }

    private static string FormarSku(string prefijo, long id) => $"{prefijo}-{id:D3}";
}
