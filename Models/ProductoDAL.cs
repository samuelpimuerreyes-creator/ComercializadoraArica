using MySql.Data.MySqlClient;

namespace ComercializadoraArica.Models
{
    public class ProductoDAL
    {
        private readonly string _connectionString;

        public ProductoDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Método para verificar la conexión
        public bool ProbarConexion()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Método ADO.NET para obtener la lista de productos
        public List<Producto> ObtenerProductos(string categoriaFiltro = "Todas")
        {
            List<Producto> lista = new List<Producto>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, nombre, stock, precio, categoria FROM productos";

                if (!string.IsNullOrEmpty(categoriaFiltro) && categoriaFiltro != "Todas")
                {
                    query += " WHERE categoria = @categoria";
                }

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(categoriaFiltro) && categoriaFiltro != "Todas")
                    {
                        cmd.Parameters.AddWithValue("@categoria", categoriaFiltro);
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Producto
                            {
                                Id = reader.GetInt32("id"),
                                Nombre = reader.GetString("nombre"),
                                Stock = reader.GetInt32("stock"),
                                Precio = reader.GetInt32("precio"),
                                Categoria = reader.GetString("categoria")
                            });
                        }
                    }
                }
            }
            return lista;
        }

        // Método ADO.NET para agregar un producto
        public void AgregarProducto(Producto prod)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO productos (nombre, stock, precio, categoria) VALUES (@nombre, @stock, @precio, @categoria)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", prod.Nombre);
                    cmd.Parameters.AddWithValue("@stock", prod.Stock);
                    cmd.Parameters.AddWithValue("@precio", prod.Precio);
                    cmd.Parameters.AddWithValue("@categoria", prod.Categoria);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Método ADO.NET para eliminar un producto
        public void EliminarProducto(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM productos WHERE id = @id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}