using System.Linq.Expressions;

namespace StreamGamePlatform.Data.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);

        // Tek satır veri çekmek için kullanılır. Eager loading ile ilişkili tabloları yükler.
        // includeProperties parametresi ile ilişkili tablolar virgülle ayrılarak belirtilir.
        T GetFirstOrDefault(Expression<Func<T, bool>> filter, string? includeProperties = null);

        // Tüm verileri listelemek için kullanılır. Filtre ve eager loading desteği sunar.
        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);

        // İlişkili tablolardaki verileri toplu silmek için kullanılır.
        void RemoveRange(IEnumerable<T> entities);
    }
}
