using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Data.Repository
{
    public class GameRepository : Repository<Game>, IGameRepository
    {
        private ApplicationDbContext _context;

        public GameRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
