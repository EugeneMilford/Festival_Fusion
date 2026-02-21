// FestivalFusion.API/Repositories/Implementation/BookingRepository.cs
using FestivalFusion.API.Data;
using FestivalFusion.API.Modals.Domain;
using FestivalFusion.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace FestivalFusion.API.Repositories.Implementation
{
    public class BookingRepository : IBookingRepository
    {
        private readonly FestivalContext dbContext;

        public BookingRepository(FestivalContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await dbContext.Bookings
                .Include(b => b.Festival)
                .Include(b => b.Performance)
                    .ThenInclude(p => p.Artist)
                .ToListAsync();
        }

        public async Task<Booking?> GetByIdAsync(Guid id)
        {
            return await dbContext.Bookings
                .Include(b => b.Festival)
                .Include(b => b.Performance)
                    .ThenInclude(p => p.Artist)
                .FirstOrDefaultAsync(b => b.BookingId == id);
        }

        public async Task<List<Booking>> GetBookingsByUserIdAsync(string userId)
        {
            return await dbContext.Bookings
                .Include(b => b.Festival)
                .Include(b => b.Performance)
                    .ThenInclude(p => p.Artist)
                .Where(b => b.UserId == userId && b.BookingStatus != "Cancelled")  
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetBookingsByFestivalIdAsync(int festivalId)
        {
            return await dbContext.Bookings
                .Include(b => b.Performance)
                    .ThenInclude(p => p.Artist)
                .Where(b => b.FestivalId == festivalId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<Booking> CreateAsync(Booking booking)
        {
            await dbContext.Bookings.AddAsync(booking);
            await dbContext.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking?> UpdateAsync(Booking booking)
        {
            var existingBooking = await dbContext.Bookings.FindAsync(booking.BookingId);
            if (existingBooking == null)
            {
                return null;
            }

            dbContext.Entry(existingBooking).CurrentValues.SetValues(booking);
            await dbContext.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking?> DeleteAsync(Guid id)
        {
            var booking = await dbContext.Bookings.FindAsync(id);
            if (booking == null)
            {
                return null;
            }

            dbContext.Bookings.Remove(booking);
            await dbContext.SaveChangesAsync();
            return booking;
        }
    }
}
