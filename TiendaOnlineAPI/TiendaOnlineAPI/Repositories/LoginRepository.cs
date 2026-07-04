using Microsoft.Data.SqlClient;
using System.Data;
using TiendaOnlineAPI.Models;
using TiendaOnlineBackend.Database;

namespace TiendaOnlineAPI.Repositories
{
    public class LoginRepository
    {
        private readonly DatabaseConnectionManager _db;

        public LoginRepository(DatabaseConnectionManager db)
        {
            _db = db;
        }

        public async Task<UsuarioLogin?> ObtenerUsuario(string usuario, string contrasenia)
        {
            using var connection = _db.GetConnection("BD_TIENDA_ONLINE");

            using var command = new SqlCommand("sp_Login_ObtenerUsuario", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Usuario", usuario);
            command.Parameters.AddWithValue("@contrasenia", contrasenia);

            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new UsuarioLogin
            {
                Id = Convert.ToInt32(reader["Id"]),
                Usuario = reader["Usuario"].ToString()!,
                Correo = reader["Correo"].ToString()!,
                PasswordHash = reader["PasswordHash"].ToString()!,
                Estado = Convert.ToBoolean(reader["Estado"]),
                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                UltimoLogin = reader["UltimoLogin"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["UltimoLogin"])
            };
        }
    }
}
