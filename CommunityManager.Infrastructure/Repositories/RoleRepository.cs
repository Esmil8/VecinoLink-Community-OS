using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Roles (Presidente, Tesorero, Secretario, Vocal, Vecino).
    /// RF1.3: Asignación de roles a los Miembros de la Directiva.
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class RoleRepository(ApplicationDbContext context)
        : GenericRepository<Role>(context), IRoleRepository
    {
        // --- RF1.3: Búsqueda de rol por nombre ---
        public async Task<Role> GetRoleByNameAsync(string name)
        {
            var role = await Context.Roles
                .FirstOrDefaultAsync(r => r.Name == name);

            return role!;
        }
    }
}
