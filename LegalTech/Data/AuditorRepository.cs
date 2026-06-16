using System.Collections.Generic;
using System.Data.SqlClient;
using LegalTech.Models;

namespace LegalTech.Data
{
    public class AuditorRepository
    {
        private const string Columns =
            "Id, Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, " +
            "NumeroCertificacion, TipoAuditoria, Entidad, Activo, FechaRegistro";

        public List<Auditor> GetAll()
        {
            var lista = new List<Auditor>();
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Auditor ORDER BY Apellidos, Nombres", cn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Map(r));
            }
            return lista;
        }

        public Auditor GetById(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Auditor WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public int Insert(Auditor e)
        {
            const string sql =
                "INSERT INTO dbo.Auditor (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, " +
                "FechaNacimiento, NumeroCertificacion, TipoAuditoria, Entidad, Activo) " +
                "OUTPUT INSERTED.Id VALUES (@Nombres, @Apellidos, @Identificacion, @Email, @Telefono, @Direccion, " +
                "@FechaNacimiento, @NumeroCertificacion, @TipoAuditoria, @Entidad, @Activo)";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddParams(cmd, e);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Auditor e)
        {
            const string sql =
                "UPDATE dbo.Auditor SET Nombres=@Nombres, Apellidos=@Apellidos, Identificacion=@Identificacion, " +
                "Email=@Email, Telefono=@Telefono, Direccion=@Direccion, FechaNacimiento=@FechaNacimiento, " +
                "NumeroCertificacion=@NumeroCertificacion, TipoAuditoria=@TipoAuditoria, Entidad=@Entidad, " +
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
            using (var cmd = new SqlCommand("DELETE FROM dbo.Auditor WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParams(SqlCommand cmd, Auditor e)
        {
            cmd.Parameters.AddWithValue("@Nombres", e.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", e.Apellidos);
            cmd.Parameters.AddWithValue("@Identificacion", e.Identificacion);
            cmd.Parameters.AddWithValue("@Email", e.Email);
            cmd.Parameters.AddWithValue("@Telefono", ((object)e.Telefono).OrDbNull());
            cmd.Parameters.AddWithValue("@Direccion", ((object)e.Direccion).OrDbNull());
            cmd.Parameters.AddWithValue("@FechaNacimiento", ((object)e.FechaNacimiento).OrDbNull());
            cmd.Parameters.AddWithValue("@NumeroCertificacion", e.NumeroCertificacion);
            cmd.Parameters.AddWithValue("@TipoAuditoria", ((object)e.TipoAuditoria).OrDbNull());
            cmd.Parameters.AddWithValue("@Entidad", ((object)e.Entidad).OrDbNull());
            cmd.Parameters.AddWithValue("@Activo", e.Activo);
        }

        private static Auditor Map(SqlDataReader r)
        {
            return new Auditor
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Nombres = r.GetString(r.GetOrdinal("Nombres")),
                Apellidos = r.GetString(r.GetOrdinal("Apellidos")),
                Identificacion = r.GetString(r.GetOrdinal("Identificacion")),
                Email = r.GetString(r.GetOrdinal("Email")),
                Telefono = r.GetStringOrNull("Telefono"),
                Direccion = r.GetStringOrNull("Direccion"),
                FechaNacimiento = r.GetDateOrNull("FechaNacimiento"),
                NumeroCertificacion = r.GetString(r.GetOrdinal("NumeroCertificacion")),
                TipoAuditoria = r.GetStringOrNull("TipoAuditoria"),
                Entidad = r.GetStringOrNull("Entidad"),
                Activo = r.GetBoolean(r.GetOrdinal("Activo")),
                FechaRegistro = r.GetDateTime(r.GetOrdinal("FechaRegistro"))
            };
        }
    }
}
