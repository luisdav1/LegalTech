using System.Collections.Generic;
using System.Data.SqlClient;
using LegalTech.Models;

namespace LegalTech.Data
{
    public class AbogadoRepository
    {
        private const string Columns =
            "Id, Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, " +
            "NumeroColegiado, Especialidad, AniosExperiencia, Activo, FechaRegistro";

        public List<Abogado> GetAll()
        {
            var lista = new List<Abogado>();
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Abogado ORDER BY Apellidos, Nombres", cn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Map(r));
            }
            return lista;
        }

        public Abogado GetById(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Abogado WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public int Insert(Abogado e)
        {
            const string sql =
                "INSERT INTO dbo.Abogado (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, " +
                "FechaNacimiento, NumeroColegiado, Especialidad, AniosExperiencia, Activo) " +
                "OUTPUT INSERTED.Id VALUES (@Nombres, @Apellidos, @Identificacion, @Email, @Telefono, @Direccion, " +
                "@FechaNacimiento, @NumeroColegiado, @Especialidad, @AniosExperiencia, @Activo)";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddParams(cmd, e);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Abogado e)
        {
            const string sql =
                "UPDATE dbo.Abogado SET Nombres=@Nombres, Apellidos=@Apellidos, Identificacion=@Identificacion, " +
                "Email=@Email, Telefono=@Telefono, Direccion=@Direccion, FechaNacimiento=@FechaNacimiento, " +
                "NumeroColegiado=@NumeroColegiado, Especialidad=@Especialidad, AniosExperiencia=@AniosExperiencia, " +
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
            using (var cmd = new SqlCommand("DELETE FROM dbo.Abogado WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParams(SqlCommand cmd, Abogado e)
        {
            cmd.Parameters.AddWithValue("@Nombres", e.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", e.Apellidos);
            cmd.Parameters.AddWithValue("@Identificacion", e.Identificacion);
            cmd.Parameters.AddWithValue("@Email", e.Email);
            cmd.Parameters.AddWithValue("@Telefono", ((object)e.Telefono).OrDbNull());
            cmd.Parameters.AddWithValue("@Direccion", ((object)e.Direccion).OrDbNull());
            cmd.Parameters.AddWithValue("@FechaNacimiento", ((object)e.FechaNacimiento).OrDbNull());
            cmd.Parameters.AddWithValue("@NumeroColegiado", e.NumeroColegiado);
            cmd.Parameters.AddWithValue("@Especialidad", ((object)e.Especialidad).OrDbNull());
            cmd.Parameters.AddWithValue("@AniosExperiencia", ((object)e.AniosExperiencia).OrDbNull());
            cmd.Parameters.AddWithValue("@Activo", e.Activo);
        }

        private static Abogado Map(SqlDataReader r)
        {
            return new Abogado
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Nombres = r.GetString(r.GetOrdinal("Nombres")),
                Apellidos = r.GetString(r.GetOrdinal("Apellidos")),
                Identificacion = r.GetString(r.GetOrdinal("Identificacion")),
                Email = r.GetString(r.GetOrdinal("Email")),
                Telefono = r.GetStringOrNull("Telefono"),
                Direccion = r.GetStringOrNull("Direccion"),
                FechaNacimiento = r.GetDateOrNull("FechaNacimiento"),
                NumeroColegiado = r.GetString(r.GetOrdinal("NumeroColegiado")),
                Especialidad = r.GetStringOrNull("Especialidad"),
                AniosExperiencia = r.GetIntOrNull("AniosExperiencia"),
                Activo = r.GetBoolean(r.GetOrdinal("Activo")),
                FechaRegistro = r.GetDateTime(r.GetOrdinal("FechaRegistro"))
            };
        }
    }
}
