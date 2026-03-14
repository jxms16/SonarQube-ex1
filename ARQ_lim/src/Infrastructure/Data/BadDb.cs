using System;
using System.Data;
using System.Data.SqlClient;

namespace Infrastructure.Data;

public static class BadDb
{
    private static readonly string _connectionString = string.Format(
        "Server=localhost;Database=master;User Id=sa;Password={0};TrustServerCertificate=True",
        Environment.GetEnvironmentVariable("DB_PASSWORD") ?? string.Empty);

    public static string ConnectionString => _connectionString;

    public static int ExecuteNonQueryUnsafe(string sql)
    {
        var conn = new SqlConnection(ConnectionString);
        var cmd = new SqlCommand(sql, conn);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public static IDataReader ExecuteReaderUnsafe(string sql)
    {
        var conn = new SqlConnection(ConnectionString);
        var cmd = new SqlCommand(sql, conn);
        conn.Open();
        return cmd.ExecuteReader();
    }
}
