using Microsoft.Data.Sqlite;
using espacioProductos;

public class ProductoRepository
{
    private string connectionString = "Data Source=DB/Tienda_final.db;";

    public int Alta(Productos producto)
    {
        int nuevoId = 0;

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "INSERT INTO Productos (Descripcion, Precio) VALUES (@desc, @prec)";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@desc", producto.descripcion);
                command.Parameters.AddWithValue("@prec", producto.precio);
                nuevoId = Convert.ToInt32(command.ExecuteScalar());
            }
        }
        return nuevoId;
    }

    public List<Productos> GetAll()
    {
        List<Productos> listaProductos = new List<Productos>();

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT idProducto, Descripcion, Precio FROM Productos";

            using (var command = new SqliteCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    listaProductos.Add(new Productos
                    {

                        idProducto = reader.GetInt32(reader.GetOrdinal("idProducto")),
                        descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                        precio = reader.GetDecimal(reader.GetOrdinal("Precio")),

                    });

                }
            }
        }
        return listaProductos;
    }
}