using Microsoft.Data.SqlClient;

namespace QuanLyUngTuyen.DAL.Repositories
{
    public abstract class RepositoryBase
    {
        private readonly SqlConnection _connection;
        private readonly Func<SqlTransaction?> _transactionProvider;

        protected RepositoryBase(SqlConnection connection, Func<SqlTransaction?> transactionProvider)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _transactionProvider = transactionProvider ?? throw new ArgumentNullException(nameof(transactionProvider));
        }

        protected SqlCommand CreateCommand(string sql)
        {
            var command = new SqlCommand(sql, _connection);
            SqlTransaction? transaction = _transactionProvider();
            if (transaction != null)
            {
                command.Transaction = transaction;
            }
            return command;
        }
    }
}
