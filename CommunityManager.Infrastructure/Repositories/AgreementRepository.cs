using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Acuerdos (Minutas de Reunión).
    /// RF2.3: Registro de acuerdos y minutas tomadas en cada reunión.
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class AgreementRepository(ApplicationDbContext context)
        : GenericRepository<Agreement>(context), IAgreementRepository
    {
        // --- RF2.3: Listar todos los acuerdos de una Reunión específica ---
        public async Task<IEnumerable<Agreement>> GetAgreementsByMeetingAsync(int meetingId)
        {
            return await Context.Agreements
                .Where(a => a.MeetingId == meetingId)
                .Include(a => a.Meeting)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Búsqueda de acuerdos por contenido/descripción ---
        public async Task<IEnumerable<Agreement>> GetAgreementsByDescriptionAsync(string description)
        {
            return await Context.Agreements
                .Where(a => a.Description.Contains(description))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
