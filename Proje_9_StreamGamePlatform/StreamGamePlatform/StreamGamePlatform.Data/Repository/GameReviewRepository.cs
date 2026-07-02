using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Data.Repository
{
    public class GameReviewRepository : Repository<GameReview>, IGameReviewRepository
    {
        private ApplicationDbContext _context;

        public GameReviewRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
