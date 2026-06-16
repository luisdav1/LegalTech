using System.Data.SqlClient;

namespace LegalTech.Data
{
    /// <summary>
    /// Traduce violaciones de restricciones UNIQUE de SQL Server a mensajes
    /// en espanol para mostrarlos en los formularios (no usamos ORM, por lo que
    /// la unicidad se valida en la base de datos y se interpreta aqui).
    /// </summary>
    public static class SqlErrorHelper
    {
        public static bool IsUniqueViolation(SqlException ex)
        {
            return ex.Number == 2627 || ex.Number == 2601;
        }

        public static string DescribeUnique(SqlException ex)
        {
            string m = ex.Message;
            if (m.Contains("Email")) return "Ya existe un registro con ese correo electronico.";
            if (m.Contains("Identificacion")) return "Ya existe un registro con esa cedula.";
            if (m.Contains("NombreUsuario")) return "Ese nombre de usuario ya esta en uso.";
            if (m.Contains("NumeroColegiado")) return "Ya existe un abogado con ese numero de colegiado.";
            if (m.Contains("MatriculaJudicial")) return "Ya existe un juez con esa matricula judicial.";
            if (m.Contains("NumeroEmpleado")) return "Ya existe un secretario con ese numero de empleado.";
            if (m.Contains("NumeroLicencia")) return "Ya existe un investigador con ese numero de licencia.";
            if (m.Contains("NumeroCertificacion")) return "Ya existe un auditor con ese numero de certificacion.";
            return "Ya existe un registro con esos datos unicos.";
        }
    }
}
