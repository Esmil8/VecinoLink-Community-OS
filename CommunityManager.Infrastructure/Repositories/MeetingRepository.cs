using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Reuniones.
    /// RF2.1: Creación de reuniones con fecha, lugar y orden del día.
    /// RF3.1: Soporte para el calendario comunitario (próximas reuniones).
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class MeetingRepository(ApplicationDbContext context)
        : GenericRepository<Meeting>(context), IMeetingRepository
    {
        // --- RF2.1 / RF3.1: Búsqueda por lugar (Location) ---
        public async Task<IEnumerable<Meeting>> GetMeetingsLocationAsync(string location)
        {
            return await Context.Meetings
                .Where(m => m.Location.Contains(location))
                .Include(m => m.Attendances)
                .Include(m => m.Agreements)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
