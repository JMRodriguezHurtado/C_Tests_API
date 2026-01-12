using GSUPAXRADARCatalogs.Core.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace GSUPAXRADARCatalogs.Infraestructure.Data
{
    /// <summary>
    /// DbConnectionFactory Class
    /// </summary>
    public class DbConnectionFactory: IDbConnectionFactory
    {
        private readonly string _connectionString;

        /// <summary>
        /// DbConnectionFactory Constructor
        /// </summary>
        /// <param name="connectionString"></param>
        /// <exception cref="ArgumentException"></exception>
        public DbConnectionFactory(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException("La cadena de conexión no puede ser nula o vacía.", nameof(connectionString));
            }

            _connectionString = connectionString;
        }

        /// <summary>
        /// Método que crea la conexion con la base de datos
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public IDbConnection CreateConnection()
        {
            try
            {
                return new SqlConnection(_connectionString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al crear la conexión a la base de datos.", ex);
            }
        }
    }
}
