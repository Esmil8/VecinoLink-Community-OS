using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Tipos de Actividad (catálogo: Reunión, Tarea, etc.).
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class ActivityTypeRepository(ApplicationDbContext context)
        : GenericRepository<ActivityType>(context), IActivityTypeRepository
    {
        // --- Búsqueda por nombre exacto del tipo ---
        public async Task<ActivityType> GetActivityTypeByNameAsync(string name)
        {
            var activityType = await Context.ActivityTypes
                .FirstOrDefaultAsync(at => at.Name == name);

            return activityType!;
        }
    }
}
