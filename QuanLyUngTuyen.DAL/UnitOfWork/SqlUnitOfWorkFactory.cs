using QuanLyUngTuyen.DAL.Connection;

namespace QuanLyUngTuyen.DAL.UnitOfWork
{
    public class SqlUnitOfWorkFactory : IUnitOfWorkFactory
    {
        public IUnitOfWork Create()
        {
            return new SqlUnitOfWork(DatabaseHelper.GetConnectionString());
        }
    }
}
