using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Estados (Pendiente, En Progreso, Completada, Activo, Inactivo).
    /// RF1.1 / RF2.4: El estado es usado tanto en Miembros como en WorkTasks.
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class StatusRepository(ApplicationDbContext context)
        : GenericRepository<Status>(context), IStatusRepository
    {
        // --- Búsqueda de estado por nombre ---
        public async Task<Status> GetStatusByNameAsync(string name)
        {
            var status = await Context.Statuses
                .FirstOrDefaultAsync(s => s.Name == name);

            return status!;
        }
    }
}
