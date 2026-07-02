using StreamGamePlatform.Data.Repository.IRepository;

namespace StreamGamePlatform.Data.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public ICategoryRepository Category => new CategoryRepository(_context);
        public IGameRepository Game => new GameRepository(_context);
        public ILibraryRepository Library => new LibraryRepository(_context);
        public IPurchaseTransactionRepository PurchaseTransaction => new PurchaseTransactionRepository(_context);
        public IGameReviewRepository GameReview => new GameReviewRepository(_context);

        public void Dispose()
        {
            _context.Dispose();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
