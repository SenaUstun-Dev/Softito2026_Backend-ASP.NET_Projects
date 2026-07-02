namespace StreamGamePlatform.Data.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Category { get; }
        IGameRepository Game { get; }
        ILibraryRepository Library { get; }
        IPurchaseTransactionRepository PurchaseTransaction { get; }
        IGameReviewRepository GameReview { get; }

        void Save();
    }
}
