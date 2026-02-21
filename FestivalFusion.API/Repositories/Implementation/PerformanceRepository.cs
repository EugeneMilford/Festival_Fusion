using FestivalFusion.API.Data;
using FestivalFusion.API.Modals.Domain;
using FestivalFusion.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace FestivalFusion.API.Repositories.Implementation
{
    public class PerformanceRepository : IPerformanceRepository
    {
        private readonly FestivalContext context;

        public PerformanceRepository(FestivalContext context)
        {
            this.context = context;
        }

        public async Task<Performance> CreateAsync(Performance performance)
        {
            await context.Performances.AddAsync(performance);
            await context.SaveChangesAsync();
            return performance;
        }

        public async Task<IEnumerable<Performance>> GetAllAsync()
        {
            return await context.Performances
                .Include(p => p.Festival)
                .Include(p => p.Artist)
                .ToListAsync();
        }

        public async Task<Performance?> GetByIdAsync(int id)
        {
            return await context.Performances
                .Include(p => p.Festival)
                .Include(p => p.Artist)
                .FirstOrDefaultAsync(p => p.PerformanceId == id);
        }

        public async Task<IEnumerable<Performance>> GetByFestivalIdAsync(int festivalId)
        {
            return await context.Performances
                .Include(p => p.Festival)
                .Include(p => p.Artist)
                .Where(p => p.FestivalId == festivalId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Performance>> GetByArtistIdAsync(int artistId)
        {
            return await context.Performances
                .Include(p => p.Festival)
                .Include(p => p.Artist)
                .Where(p => p.ArtistId == artistId)
                .ToListAsync();
        }

        public async Task<Performance?> UpdateAsync(Performance performance)
        {
            var existing = await context.Performances.FindAsync(performance.PerformanceId);
            if (existing == null) return null;

            existing.PerformanceDate = performance.PerformanceDate;
            existing.StartTime = performance.StartTime;
            existing.EndTime = performance.EndTime;
            existing.Stage = performance.Stage;
            existing.AvailableTickets = performance.AvailableTickets;
            existing.TicketPrice = performance.TicketPrice;

            await context.SaveChangesAsync();
            return existing;
        }

        public async Task<Performance?> DeleteAsync(int id)
        {
            var performance = await context.Performances.FindAsync(id);
            if (performance == null) return null;

            context.Performances.Remove(performance);
            await context.SaveChangesAsync();
            return performance;
        }
    }
}
