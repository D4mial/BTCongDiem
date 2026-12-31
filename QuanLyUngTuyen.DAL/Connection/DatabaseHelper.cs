using System.Configuration;

namespace QuanLyUngTuyen.DAL.Connection
{
    public static class DatabaseHelper
    {
        private const string ConnectionStringName = "CandidatesDb";

        public static string GetConnectionString()
        {
            string? connectionString = ConfigurationManager.ConnectionStrings[ConnectionStringName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Không tìm thấy chuỗi kết nối '{ConnectionStringName}' trong file App.config.");
            }

            return connectionString;
        }
    }
}
