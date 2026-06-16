using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LegalTech.Data
{
    /// <summary>
    /// Punto central de acceso a la base de datos mediante ADO.NET.
    /// Lee la cadena de conexión "LegalTechDb" definida en Web.config,
    /// de modo que la cadena no se repita por el resto del código.
    /// </summary>
    public static class Db
    {
        /// <summary>Cadena de conexión "LegalTechDb" tomada de Web.config.</summary>
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["LegalTechDb"].ConnectionString;

        /// <summary>
        /// Crea una conexión YA ABIERTA. El llamador es responsable de cerrarla,
        /// idealmente con un bloque using:
        ///   using (var cn = Db.OpenConnection())
        ///   using (var cmd = new SqlCommand("SELECT ...", cn)) { ... }
        /// </summary>
        public static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Comprueba que la base de datos responde. Devuelve true si la
        /// conexión se abre correctamente; útil para una página de diagnóstico.
        /// </summary>
        public static bool CanConnect()
        {
            try
            {
                using (var cn = OpenConnection())
                using (var cmd = new SqlCommand("SELECT 1", cn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteScalar();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
