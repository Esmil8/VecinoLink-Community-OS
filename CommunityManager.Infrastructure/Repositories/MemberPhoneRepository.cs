using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Teléfonos de Miembro (relación 1:N entre Member y MemberPhone).
    /// RF1.1: Almacena múltiples teléfonos por Miembro con su tipo (Cel, Casa, Trabajo).
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class MemberPhoneRepository(ApplicationDbContext context)
        : GenericRepository<MemberPhone>(context), IMemberPhoneRepository
    {
        // --- Listar todos los teléfonos de un Miembro ---
        public async Task<IEnumerable<MemberPhone>> GetMemberPhonesByMemberAsync(int memberId)
        {
            return await Context.MemberPhones
                .Where(mp => mp.MemberId == memberId)
                .Include(mp => mp.PhoneType)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Filtrar teléfonos por tipo (Celular, Fijo, Trabajo, etc.) ---
        public async Task<IEnumerable<MemberPhone>> GetMemberPhonesByPhoneTypeAsync(int phoneTypeId)
        {
            return await Context.MemberPhones
                .Where(mp => mp.PhoneTypeId == phoneTypeId)
                .Include(mp => mp.Member)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Búsqueda por número de teléfono ---
        public async Task<IEnumerable<MemberPhone>> GetMemberPhonesByPhoneNumberAsync(string phoneNumber)
        {
            return await Context.MemberPhones
                .Where(mp => mp.PhoneNumber.Contains(phoneNumber))
                .Include(mp => mp.Member)
                .Include(mp => mp.PhoneType)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
