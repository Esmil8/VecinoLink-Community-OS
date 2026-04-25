using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Actividades (Meeting y WorkTask heredan de Activity).
    /// RF2.1 / RF2.4: Soporte para listar por tipo de actividad y título.
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class ActivityRepository(ApplicationDbContext context)
        : GenericRepository<Activity>(context), IActivityRepository
    {
        // --- Búsqueda por tipo de actividad (ej: Reunión, Tarea) ---
        public async Task<IEnumerable<Activity>> GetActivitiesByTypeAsync(int activityTypeId)
        {
            return await Context.Activities
                .Where(a => a.ActivityTypeId == activityTypeId)
                .Include(a => a.ActivityType)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Búsqueda por título (búsqueda parcial insensible a mayúsculas) ---
        public async Task<IEnumerable<Activity>> GetActivitiesByTitleAsync(string title)
        {
            return await Context.Activities
                .Where(a => a.Title.Contains(title))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
