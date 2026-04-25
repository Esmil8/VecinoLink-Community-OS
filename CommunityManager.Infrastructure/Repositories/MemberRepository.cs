using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Miembros. Implementa las consultas específicas del RF1.2:
    /// búsqueda por nombre, cédula (NationalId), dirección y teléfono.
    /// RF1.3: Búsqueda por rol para identificar a la Directiva.
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class MemberRepository(ApplicationDbContext context)
        : GenericRepository<Member>(context), IMemberRepository
    {
        // --- RF1.2: Búsqueda por Cédula (NationalId) ---
        public async Task<IEnumerable<Member>> GetMembersByNationalIdAsync(string nationalId)
        {
            return await Context.Members
                .Where(m => m.NationalId.Contains(nationalId))
                .AsNoTracking()
                .ToListAsync();
        }

        // --- RF1.2: Búsqueda por Email ---
        public async Task<IEnumerable<Member>> GetMembersByEmailAsync(string email)
        {
            return await Context.Members
                .Where(m => m.Email.Contains(email))
                .AsNoTracking()
                .ToListAsync();
        }

        // --- RF1.2: Búsqueda por Dirección / Manzana / Calle ---
        public async Task<IEnumerable<Member>> GetMembersByAddressAsync(string address)
        {
            return await Context.Members
                .Where(m => m.Address.Contains(address))
                .AsNoTracking()
                .ToListAsync();
        }

        // --- RF1.3: Búsqueda por Rol (Presidente, Tesorero, Secretario, etc.) ---
        public async Task<IEnumerable<Member>> GetMembersByRoleAsync(int roleId)
        {
            return await Context.Members
                .Where(m => m.RoleId == roleId)
                .Include(m => m.Role)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Búsqueda por Número de Teléfono (vía join con la tabla MemberPhones) ---
        public async Task<IEnumerable<Member>> GetMembersByPhoneAsync(string phone)
        {
            // Join explícito para no depender de que Member exponga
            // una colección de MemberPhones en sus navigation properties.
            var memberIds = await Context.MemberPhones
                .Where(mp => mp.PhoneNumber.Contains(phone))
                .Select(mp => mp.MemberId)
                .Distinct()
                .ToListAsync();

            return await Context.Members
                .Where(m => memberIds.Contains(m.MemberId))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
