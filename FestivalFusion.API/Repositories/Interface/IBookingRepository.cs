// FestivalFusion.API/Repositories/Interface/IBookingRepository.cs
using FestivalFusion.API.Modals.Domain;

namespace FestivalFusion.API.Repositories.Interface
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(Guid id);
        Task<List<Booking>> GetBookingsByUserIdAsync(string userId);
        Task<List<Booking>> GetBookingsByFestivalIdAsync(int festivalId); 
        Task<Booking> CreateAsync(Booking booking);
        Task<Booking?> UpdateAsync(Booking booking);
        Task<Booking?> DeleteAsync(Guid id);
    }
}