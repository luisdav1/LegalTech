using System;
using System.Data;

namespace LegalTech.Data
{
    /// <summary>Lectura segura de columnas que pueden ser NULL.</summary>
    public static class DataReaderExtensions
    {
        public static string GetStringOrNull(this IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetString(i);
        }

        public static DateTime? GetDateOrNull(this IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (DateTime?)null : r.GetDateTime(i);
        }

        public static int? GetIntOrNull(this IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (int?)null : r.GetInt32(i);
        }

        /// <summary>Convierte null en DBNull para los parametros de SqlCommand.</summary>
        public static object OrDbNull(this object value)
        {
            return value ?? DBNull.Value;
        }
    }
}
