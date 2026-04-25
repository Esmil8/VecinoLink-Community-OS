using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Tipos de Teléfono (catálogo: Celular, Fijo, Trabajo, etc.).
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class PhoneTypeRepository(ApplicationDbContext context)
        : GenericRepository<PhoneType>(context), IPhoneTypeRepository
    {
        // --- Búsqueda por nombre exacto del tipo de teléfono ---
        public async Task<PhoneType> GetPhoneTypeByNameAsync(string name)
        {
            var phoneType = await Context.PhoneTypes
                .FirstOrDefaultAsync(pt => pt.Name == name);

            return phoneType!;
        }
    }
}
