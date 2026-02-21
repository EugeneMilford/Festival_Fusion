// FestivalFusion.API/Repositories/Interface/IFestivalRepository.cs
using FestivalFusion.API.Modals.Domain;

namespace FestivalFusion.API.Repositories.Interface
{
    public interface IFestivalRepository
    {
        Task<Festival> CreateAsync(Festival festival);
        Task<IEnumerable<Festival>> GetAllAsync();
        Task<Festival?> GetByIdAsync(int id); // Changed back to int
        Task<Festival?> UpdateAsync(Festival festival);
        Task<Festival?> DeleteAsync(int id); // Changed back to int
    }
}
