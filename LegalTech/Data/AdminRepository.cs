using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LegalTech.Models;

namespace LegalTech.Data
{
    public class AdminRepository
    {
        private const string Columns =
            "Id, Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, " +
            "NombreUsuario, ContrasenaHash, UltimoAcceso, Activo, FechaRegistro";

        public List<Admin> GetAll()
        {
            var lista = new List<Admin>();
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Admin ORDER BY Apellidos, Nombres", cn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Map(r));
            }
            return lista;
        }

        public Admin GetById(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Admin WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public Admin GetByUsername(string nombreUsuario)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Admin WHERE NombreUsuario = @U", cn))
            {
                cmd.Parameters.AddWithValue("@U", nombreUsuario);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public int Insert(Admin a)
        {
            const string sql =
                "INSERT INTO dbo.Admin (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, " +
                "FechaNacimiento, NombreUsuario, ContrasenaHash, Activo) " +
                "OUTPUT INSERTED.Id VALUES (@Nombres, @Apellidos, @Identificacion, @Email, @Telefono, @Direccion, " +
                "@FechaNacimiento, @NombreUsuario, @ContrasenaHash, @Activo)";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddCommon(cmd, a);
                cmd.Parameters.AddWithValue("@NombreUsuario", a.NombreUsuario);
                cmd.Parameters.AddWithValue("@ContrasenaHash", a.ContrasenaHash);
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>Actualiza el admin. Si nuevoHash es null, conserva la contrasena actual.</summary>
        public void Update(Admin a, string nuevoHash)
        {
            string sql =
                "UPDATE dbo.Admin SET Nombres=@Nombres, Apellidos=@Apellidos, Identificacion=@Identificacion, " +
                "Email=@Email, Telefono=@Telefono, Direccion=@Direccion, FechaNacimiento=@FechaNacimiento, " +
                "NombreUsuario=@NombreUsuario, Activo=@Activo" +
                (nuevoHash != null ? ", ContrasenaHash=@ContrasenaHash" : "") +
                " WHERE Id=@Id";
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AddCommon(cmd, a);
                cmd.Parameters.AddWithValue("@NombreUsuario", a.NombreUsuario);
                cmd.Parameters.AddWithValue("@Id", a.Id);
                if (nuevoHash != null) cmd.Parameters.AddWithValue("@ContrasenaHash", nuevoHash);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.Admin WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void TouchUltimoAcceso(int id)
        {
            using (var cn = Db.OpenConnection())
            using (var cmd = new SqlCommand("UPDATE dbo.Admin SET UltimoAcceso = SYSDATETIME() WHERE Id = @Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddCommon(SqlCommand cmd, Admin a)
        {
            cmd.Parameters.AddWithValue("@Nombres", a.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", a.Apellidos);
            cmd.Parameters.AddWithValue("@Identificacion", a.Identificacion);
            cmd.Parameters.AddWithValue("@Email", a.Email);
            cmd.Parameters.AddWithValue("@Telefono", ((object)a.Telefono).OrDbNull());
            cmd.Parameters.AddWithValue("@Direccion", ((object)a.Direccion).OrDbNull());
            cmd.Parameters.AddWithValue("@FechaNacimiento", ((object)a.FechaNacimiento).OrDbNull());
            cmd.Parameters.AddWithValue("@Activo", a.Activo);
        }

        private static Admin Map(SqlDataReader r)
        {
            return new Admin
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Nombres = r.GetString(r.GetOrdinal("Nombres")),
                Apellidos = r.GetString(r.GetOrdinal("Apellidos")),
                Identificacion = r.GetString(r.GetOrdinal("Identificacion")),
                Email = r.GetString(r.GetOrdinal("Email")),
                Telefono = r.GetStringOrNull("Telefono"),
                Direccion = r.GetStringOrNull("Direccion"),
                FechaNacimiento = r.GetDateOrNull("FechaNacimiento"),
                NombreUsuario = r.GetString(r.GetOrdinal("NombreUsuario")),
                ContrasenaHash = r.GetString(r.GetOrdinal("ContrasenaHash")),
                UltimoAcceso = r.GetDateOrNull("UltimoAcceso"),
                Activo = r.GetBoolean(r.GetOrdinal("Activo")),
                FechaRegistro = r.GetDateTime(r.GetOrdinal("FechaRegistro"))
            };
        }
    }
}
