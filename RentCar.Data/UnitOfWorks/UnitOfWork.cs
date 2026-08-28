using System.Threading.Tasks;
using RentCar.Core.UnitOfWorks;
using RentCar.Data.Contexts;

namespace RentCar.Data.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RentCarDbContext _context;

        public UnitOfWork(RentCarDbContext context)
        {
            _context = context;
        }
        public void Commit()
        {
            _context.SaveChanges();
        }
        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}