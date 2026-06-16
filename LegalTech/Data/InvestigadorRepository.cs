using System.Collections.Generic;
using System.Data.SqlClient;
using LegalTech.Models;

namespace LegalTech.Data
{
    public class InvestigadorRepository
    {
        private const string Columns =
            "Id, Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, " +
            "NumeroLicencia, AreaEspecializacion, Organismo, Activo, FechaRegistro";

        public List<Investigador> GetAll()
        {
            var lista = new List<Investigador>();
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Investigador ORDER BY Apellidos, Nombres", cn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Map(r));
            }
            return lista;
        }

        public Investigador GetById(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Investigador WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public int Insert(Investigador e)
        {
            const string sql =
                "INSERT INTO dbo.Investigador (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, " +
                "FechaNacimiento, NumeroLicencia, AreaEspecializacion, Organismo, Activo) " +
                "OUTPUT INSERTED.Id VALUES (@Nombres, @Apellidos, @Identificacion, @Email, @Telefono, @Direccion, " +
                "@FechaNacimiento, @NumeroLicencia, @AreaEspecializacion, @Organismo, @Activo)";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddParams(cmd, e);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Investigador e)
        {
            const string sql =
                "UPDATE dbo.Investigador SET Nombres=@Nombres, Apellidos=@Apellidos, Identificacion=@Identificacion, " +
                "Email=@Email, Telefono=@Telefono, Direccion=@Direccion, FechaNacimiento=@FechaNacimiento, " +
                "NumeroLicencia=@NumeroLicencia, AreaEspecializacion=@AreaEspecializacion, Organismo=@Organismo, " +
                "Activo=@Activo WHERE Id=@Id";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddParams(cmd, e);
                cmd.Parameters.AddWithValue("@Id", e.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.Investigador WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParams(SqlCommand cmd, Investigador e)
        {
            cmd.Parameters.AddWithValue("@Nombres", e.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", e.Apellidos);
            cmd.Parameters.AddWithValue("@Identificacion", e.Identificacion);
            cmd.Parameters.AddWithValue("@Email", e.Email);
            cmd.Parameters.AddWithValue("@Telefono", ((object)e.Telefono).OrDbNull());
            cmd.Parameters.AddWithValue("@Direccion", ((object)e.Direccion).OrDbNull());
            cmd.Parameters.AddWithValue("@FechaNacimiento", ((object)e.FechaNacimiento).OrDbNull());
            cmd.Parameters.AddWithValue("@NumeroLicencia", e.NumeroLicencia);
            cmd.Parameters.AddWithValue("@AreaEspecializacion", ((object)e.AreaEspecializacion).OrDbNull());
            cmd.Parameters.AddWithValue("@Organismo", ((object)e.Organismo).OrDbNull());
            cmd.Parameters.AddWithValue("@Activo", e.Activo);
        }

        private static Investigador Map(SqlDataReader r)
        {
            return new Investigador
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Nombres = r.GetString(r.GetOrdinal("Nombres")),
                Apellidos = r.GetString(r.GetOrdinal("Apellidos")),
                Identificacion = r.GetString(r.GetOrdinal("Identificacion")),
                Email = r.GetString(r.GetOrdinal("Email")),
                Telefono = r.GetStringOrNull("Telefono"),
                Direccion = r.GetStringOrNull("Direccion"),
                FechaNacimiento = r.GetDateOrNull("FechaNacimiento"),
                NumeroLicencia = r.GetString(r.GetOrdinal("NumeroLicencia")),
                AreaEspecializacion = r.GetStringOrNull("AreaEspecializacion"),
                Organismo = r.GetStringOrNull("Organismo"),
                Activo = r.GetBoolean(r.GetOrdinal("Activo")),
                FechaRegistro = r.GetDateTime(r.GetOrdinal("FechaRegistro"))
            };
        }
    }
}
