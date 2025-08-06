

using Domain.BaseEntities;

namespace Application.Commons.Interfaces
{
    public interface IRepository<T> where T : BaseEntity, new()
    {
        Task<T> CreateAsyns(T entity);
        Task<List<T>> CreateManyAsyns(List<T> entity);
        Task<T> UpadateAsync(T entity);
        Task<T> SaveChangesAsync(T entity);
        IQueryable<T> GetQuery();
    }
}
