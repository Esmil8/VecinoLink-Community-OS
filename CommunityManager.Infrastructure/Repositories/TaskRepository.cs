using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Tareas de Trabajo (WorkTask).
    /// RF2.4: Asignación de tareas con responsable, fecha límite y estado.
    /// RF3.2: Soporte para listar tareas próximas a vencer.
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class TaskRepository(ApplicationDbContext context)
        : GenericRepository<WorkTask>(context), ITaskRepository
    {
        // --- RF2.4: Listar tareas asignadas a un Miembro específico ---
        public async Task<IEnumerable<WorkTask>> GetTasksByMemberAsync(int memberId)
        {
            return await Context.Tasks
                .Where(t => t.AssigneeId == memberId)
                .Include(t => t.Assignee)
                .Include(t => t.Status)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- RF2.4 / RF3.2: Listar tareas por Estado (Pendiente, En Progreso, Completada) ---
        public async Task<IEnumerable<WorkTask>> GetTasksByStatusAsync(int statusId)
        {
            return await Context.Tasks
                .Where(t => t.StatusId == statusId)
                .Include(t => t.Assignee)
                .Include(t => t.Status)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
