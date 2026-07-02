using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Data.Repository
{
    public class LibraryRepository : Repository<Library>, ILibraryRepository
    {
        private ApplicationDbContext _context;

        public LibraryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
