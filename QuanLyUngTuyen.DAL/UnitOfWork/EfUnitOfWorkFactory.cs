using Microsoft.EntityFrameworkCore;
using QuanLyUngTuyen.DAL.Connection;
using QuanLyUngTuyen.DAL.Context;

namespace QuanLyUngTuyen.DAL.UnitOfWork
{
    public class EfUnitOfWorkFactory : IUnitOfWorkFactory
    {
        public IUnitOfWork Create()
        {
            DbContextOptions<CandidatesDbContext> options = new DbContextOptionsBuilder<CandidatesDbContext>()
                .UseSqlServer(DatabaseHelper.GetConnectionString())
                .Options;

            return new EfUnitOfWork(new CandidatesDbContext(options));
        }
    }
}
