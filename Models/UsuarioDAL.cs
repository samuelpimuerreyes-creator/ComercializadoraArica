using MySql.Data.MySqlClient;

namespace ComercializadoraArica.Models
{
    public class UsuarioDAL
    {
        private readonly string _connectionString;

        public UsuarioDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Validar si el usuario y contraseña existen en MySQL
        public bool ValidarUsuario(string credencial, string clave)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                // Permite loguearse buscando coincidencia en 'usuario' O en 'correo'
                string query = "SELECT COUNT(*) FROM usuarios WHERE (usuario = @credencial OR correo = @credencial) AND clave = @clave";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@credencial", credencial);
                    cmd.Parameters.AddWithValue("@clave", clave);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }