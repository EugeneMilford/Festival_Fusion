using FestivalFusion.API.Modals.Domain;

namespace FestivalFusion.API.Repositories.Interface
{
    public interface IPerformanceRepository
    {
        Task<Performance> CreateAsync(Performance performance);
        Task<IEnumerable<Performance>> GetAllAsync();
        Task<Performance?> GetByIdAsync(int id);
        Task<IEnumerable<Performance>> GetByFestivalIdAsync(int festivalId);
        Task<IEnumerable<Performance>> GetByArtistIdAsync(int artistId);
        Task<Performance?> UpdateAsync(Performance performance);
        Task<Performance?> DeleteAsync(int id);
    }
}
