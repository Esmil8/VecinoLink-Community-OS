using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Implementación genérica del patrón Repository que provee operaciones CRUD
    /// comunes para cualquier entidad del dominio.
    /// RNF4: Todas las operaciones son asíncronas (async/await).
    /// </summary>
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        // Contexto expuesto como campo protegido para que los repositorios hijos
        // puedan acceder a otros DbSets sin re-capturar parámetros del constructor.
        protected readonly ApplicationDbContext Context;

        // DbSet tipado para la entidad T.
        protected readonly DbSet<T> DbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        /// <inheritdoc/>
        public async Task<T> GetByIdAsync(int id)
        {
            var entity = await DbSet.FindAsync(id);
            return entity!;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await DbSet.ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<T> AddAsync(T entity)
        {
            await DbSet.AddAsync(entity);
            await Context.SaveChangesAsync();
            return entity;
        }

        /// <inheritdoc/>
        public async Task<T> UpdateAsync(T entity)
        {
            var entry = Context.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                DbSet.Update(entity);
            }
            
            await Context.SaveChangesAsync();
            return entity;
        }

        /// <inheritdoc/>
        public async Task<T> DeleteAsync(T entity)
        {
            DbSet.Remove(entity);
            await Context.SaveChangesAsync();
            return entity;
        }
    }
}
