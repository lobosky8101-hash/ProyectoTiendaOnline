using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiendaOnlineBackend.Helpers;

namespace TiendaOnlineBackend.Database
{
    public class DatabaseConnectionManager
    {
        private readonly IConfiguration _configuration;
        private readonly EncryptionHelper _encryptionHelper;
        private readonly IHostEnvironment _environment;

        public DatabaseConnectionManager(IConfiguration configuration, EncryptionHelper encryptionSettings, IHostEnvironment environment)
        {
            _configuration = configuration;
            _encryptionHelper = encryptionSettings;
            _environment = environment;
        }

        public SqlConnection GetConnection(string databaseName)
        {

            var connectionString = _configuration.GetConnectionString(databaseName);

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new Exception($"No se encontró la cadena de conexión '{databaseName}'.");

            var connection = new SqlConnection(connectionString);
            connection.Open();

            return connection;
            
        }
    }
}
