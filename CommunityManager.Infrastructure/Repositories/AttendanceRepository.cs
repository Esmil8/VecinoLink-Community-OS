using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de Asistencia (relación N:M entre Member y Meeting).
    /// RF2.2: El sistema permite registrar qué miembros asistieron a cada reunión.
    /// NOTA: Attendance usa clave compuesta (MeetingId + MemberId).
    ///       GetByIdAsync de la clase base NO aplica directamente; se usan los métodos
    ///       específicos de esta clase para las consultas reales.
    /// RNF4: Todas las operaciones son asíncronas.
    /// </summary>
    public class AttendanceRepository(ApplicationDbContext context)
        : GenericRepository<Attendance>(context), IAttendanceRepository
    {
        // --- RF2.2: Listar todos los asistentes de una Reunión ---
        public async Task<IEnumerable<Attendance>> GetAttendancesByMeetingAsync(int meetingId)
        {
            return await Context.Attendances
                .Where(a => a.MeetingId == meetingId)
                .Include(a => a.Member)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Historial de asistencia de un Miembro ---
        public async Task<IEnumerable<Attendance>> GetAttendancesByMemberAsync(int memberId)
        {
            return await Context.Attendances
                .Where(a => a.MemberId == memberId)
                .Include(a => a.Meeting)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Filtrar por presencia (true = asistió, false = ausente) ---
        public async Task<IEnumerable<Attendance>> GetAttendancesByIsPresentAsync(bool isPresent)
        {
            return await Context.Attendances
                .Where(a => a.IsPresent == isPresent)
                .Include(a => a.Member)
                .Include(a => a.Meeting)
                .AsNoTracking()
                .ToListAsync();
        }

        // --- Búsqueda por nota/observación de asistencia ---
        public async Task<IEnumerable<Attendance>> GetAttendancesByNoteAsync(string note)
        {
            return await Context.Attendances
                .Where(a => a.Note.Contains(note))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
