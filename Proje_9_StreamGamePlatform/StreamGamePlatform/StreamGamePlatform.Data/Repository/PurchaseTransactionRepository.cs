using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Data.Repository
{
    public class PurchaseTransactionRepository : Repository<PurchaseTransaction>, IPurchaseTransactionRepository
    {
        private ApplicationDbContext _context;

        public PurchaseTransactionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
