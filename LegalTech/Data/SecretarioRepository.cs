using System.Collections.Generic;
using System.Data.SqlClient;
using LegalTech.Models;

namespace LegalTech.Data
{
    public class SecretarioRepository
    {
        private const string Columns =
            "Id, Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, " +
            "NumeroEmpleado, Departamento, Activo, FechaRegistro";

        public List<Secretario> GetAll()
        {
            var lista = new List<Secretario>();
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Secretario ORDER BY Apellidos, Nombres", cn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Map(r));
            }
            return lista;
        }

        public Secretario GetById(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Secretario WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public int Insert(Secretario e)
        {
            const string sql =
                "INSERT INTO dbo.Secretario (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, " +
                "FechaNacimiento, NumeroEmpleado, Departamento, Activo) " +
                "OUTPUT INSERTED.Id VALUES (@Nombres, @Apellidos, @Identificacion, @Email, @Telefono, @Direccion, " +
                "@FechaNacimiento, @NumeroEmpleado, @Departamento, @Activo)";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddParams(cmd, e);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Secretario e)
        {
            const string sql =
                "UPDATE dbo.Secretario SET Nombres=@Nombres, Apellidos=@Apellidos, Identificacion=@Identificacion, " +
                "Email=@Email, Telefono=@Telefono, Direccion=@Direccion, FechaNacimiento=@FechaNacimiento, " +
                "NumeroEmpleado=@NumeroEmpleado, Departamento=@Departamento, Activo=@Activo WHERE Id=@Id";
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
            using (var cmd = new SqlCommand("DELETE FROM dbo.Secretario WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParams(SqlCommand cmd, Secretario e)
        {
            cmd.Parameters.AddWithValue("@Nombres", e.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", e.Apellidos);
            cmd.Parameters.AddWithValue("@Identificacion", e.Identificacion);
            cmd.Parameters.AddWithValue("@Email", e.Email);
            cmd.Parameters.AddWithValue("@Telefono", ((object)e.Telefono).OrDbNull());
            cmd.Parameters.AddWithValue("@Direccion", ((object)e.Direccion).OrDbNull());
            cmd.Parameters.AddWithValue("@FechaNacimiento", ((object)e.FechaNacimiento).OrDbNull());
            cmd.Parameters.AddWithValue("@NumeroEmpleado", e.NumeroEmpleado);
            cmd.Parameters.AddWithValue("@Departamento", ((object)e.Departamento).OrDbNull());
            cmd.Parameters.AddWithValue("@Activo", e.Activo);
        }

        private static Secretario Map(SqlDataReader r)
        {
            return new Secretario
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Nombres = r.GetString(r.GetOrdinal("Nombres")),
                Apellidos = r.GetString(r.GetOrdinal("Apellidos")),
                Identificacion = r.GetString(r.GetOrdinal("Identificacion")),
                Email = r.GetString(r.GetOrdinal("Email")),
                Telefono = r.GetStringOrNull("Telefono"),
                Direccion = r.GetStringOrNull("Direccion"),
                FechaNacimiento = r.GetDateOrNull("FechaNacimiento"),
                NumeroEmpleado = r.GetString(r.GetOrdinal("NumeroEmpleado")),
                Departamento = r.GetStringOrNull("Departamento"),
                Activo = r.GetBoolean(r.GetOrdinal("Activo")),
                FechaRegistro = r.GetDateTime(r.GetOrdinal("FechaRegistro"))
            };
        }
    }
}
