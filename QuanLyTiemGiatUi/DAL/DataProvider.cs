using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyTiemGiatUi.DAL
{
    public static class DataProvider
    {
        private static readonly string connStr =
            @"Server=localhost;Database=QuanLyTiemGiat;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(connStr);
        }
        public static bool KiemTraKetNoi(out string loi)
        {
            try
            {
                using var conn = new SqlConnection(connStr);
                conn.Open();
                loi = "";
                return true;
            }
            catch (Exception ex)
            {
                loi = ex.Message;
                return false;
            }
        }

        // SELECT: trả về bảng dữ liệu
        public static DataTable ExecuteQuery(string sql, Dictionary<string, object>? p = null)
        {
            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand(sql, conn);
            ThemThamSo(cmd, p);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        // INSERT / UPDATE / DELETE: trả về số dòng bị ảnh hưởng
        public static int ExecuteNonQuery(string sql, Dictionary<string, object>? p = null)
        {
            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand(sql, conn);
            ThemThamSo(cmd, p);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        // Lấy một giá trị (COUNT, SUM, một ô dữ liệu...)
        public static object? ExecuteScalar(string sql, Dictionary<string, object>? p = null)
        {
            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand(sql, conn);
            ThemThamSo(cmd, p);
            conn.Open();
            return cmd.ExecuteScalar();
        }

        private static void ThemThamSo(SqlCommand cmd, Dictionary<string, object>? p)
        {
            if (p == null) return;
            foreach (var kv in p)
                cmd.Parameters.AddWithValue(kv.Key, kv.Value ?? DBNull.Value);
        }
    }
}