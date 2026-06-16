using System.Collections.Generic;
using System.Data.SqlClient;
using LegalTech.Models;

namespace LegalTech.Data
{
    public class ClienteRepository
    {
        private const string Columns =
            "Id, Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, " +
            "TipoCliente, RazonSocial, Ocupacion, Activo, FechaRegistro";

        public List<Cliente> GetAll()
        {
            var lista = new List<Cliente>();
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Cliente ORDER BY Apellidos, Nombres", cn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Map(r));
            }
            return lista;
        }

        public Cliente GetById(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Cliente WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public int Insert(Cliente e)
        {
            const string sql =
                "INSERT INTO dbo.Cliente (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, " +
                "FechaNacimiento, TipoCliente, RazonSocial, Ocupacion, Activo) " +
                "OUTPUT INSERTED.Id VALUES (@Nombres, @Apellidos, @Identificacion, @Email, @Telefono, @Direccion, " +
                "@FechaNacimiento, @TipoCliente, @RazonSocial, @Ocupacion, @Activo)";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddParams(cmd, e);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Cliente e)
        {
            const string sql =
                "UPDATE dbo.Cliente SET Nombres=@Nombres, Apellidos=@Apellidos, Identificacion=@Identificacion, " +
                "Email=@Email, Telefono=@Telefono, Direccion=@Direccion, FechaNacimiento=@FechaNacimiento, " +
                "TipoCliente=@TipoCliente, RazonSocial=@RazonSocial, Ocupacion=@Ocupacion, Activo=@Activo WHERE Id=@Id";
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
            using (var cmd = new SqlCommand("DELETE FROM dbo.Cliente WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParams(SqlCommand cmd, Cliente e)
        {
            cmd.Parameters.AddWithValue("@Nombres", e.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", e.Apellidos);
            cmd.Parameters.AddWithValue("@Identificacion", e.Identificacion);
            cmd.Parameters.AddWithValue("@Email", e.Email);
            cmd.Parameters.AddWithValue("@Telefono", ((object)e.Telefono).OrDbNull());
            cmd.Parameters.AddWithValue("@Direccion", ((object)e.Direccion).OrDbNull());
            cmd.Parameters.AddWithValue("@FechaNacimiento", ((object)e.FechaNacimiento).OrDbNull());
            cmd.Parameters.AddWithValue("@TipoCliente", e.TipoCliente);
            cmd.Parameters.AddWithValue("@RazonSocial", ((object)e.RazonSocial).OrDbNull());
            cmd.Parameters.AddWithValue("@Ocupacion", ((object)e.Ocupacion).OrDbNull());
            cmd.Parameters.AddWithValue("@Activo", e.Activo);
        }

        private static Cliente Map(SqlDataReader r)
        {
            return new Cliente
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Nombres = r.GetString(r.GetOrdinal("Nombres")),
                Apellidos = r.GetString(r.GetOrdinal("Apellidos")),
                Identificacion = r.GetString(r.GetOrdinal("Identificacion")),
                Email = r.GetString(r.GetOrdinal("Email")),
                Telefono = r.GetStringOrNull("Telefono"),
                Direccion = r.GetStringOrNull("Direccion"),
                FechaNacimiento = r.GetDateOrNull("FechaNacimiento"),
                TipoCliente = r.GetString(r.GetOrdinal("TipoCliente")),
                RazonSocial = r.GetStringOrNull("RazonSocial"),
                Ocupacion = r.GetStringOrNull("Ocupacion"),
                Activo = r.GetBoolean(r.GetOrdinal("Activo")),
                FechaRegistro = r.GetDateTime(r.GetOrdinal("FechaRegistro"))
            };
        }
    }
}
