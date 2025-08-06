using Application.Commons.Interfaces;
using Domain.BaseEntities;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.Repositories
{
    public class Repository<T>(PostgreContext postgreContext) : IRepository<T> where T : BaseEntity, new()
    {
        public async Task<T> CreateAsyns(T entity)
        {
            // AddAsync => postgresqlde insert işlemi yap
            await postgreContext.Set<T>().AddAsync(entity);

            await postgreContext.SaveChangesAsync();

            return entity;
        }

        public async Task<List<T>> CreateManyAsyns(List<T> entity)
        {
            // AddAsync => postgresqlde insert işlemi yap
            await postgreContext.Set<T>().AddRangeAsync(entity);

            await postgreContext.SaveChangesAsync();

            return entity;
        }

        public async Task<T> UpadateAsync(T entity)
        {
            // postgresqlde Günnceleme işlemi yapar işlemi yap
            postgreContext.Entry(entity).State = EntityState.Modified;

            await postgreContext.SaveChangesAsync();

            return entity;
        }
        public async Task<T> SaveChangesAsync(T entity)
        {
            // postgresqlde Remove işlemi yapar işlemi yap
            postgreContext.Set<T>().Remove(entity);
            await postgreContext.SaveChangesAsync();

            return entity;
        }

        public IQueryable<T> GetQuery()
        {
            return postgreContext.Set<T>().AsQueryable();
        }

    }
}
