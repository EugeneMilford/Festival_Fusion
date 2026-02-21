using FestivalFusion.API.Modals.Domain;
using FestivalFusion.API.Models.Domain;
using FestivalFusion.API.Models.DTO;
using FestivalFusion.API.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FestivalFusion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBookingRepository bookingRepository;
        private readonly IFestivalRepository festivalRepository;

        public BookingController(
            IBookingRepository bookingRepository,
            IFestivalRepository festivalRepository)
        {
            this.bookingRepository = bookingRepository;
            this.festivalRepository = festivalRepository;
        }

        // GET: api/booking/my-bookings
        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var bookings = await bookingRepository.GetBookingsByUserIdAsync(userId);
            var response = bookings.Select(b => MapToDto(b)).ToList();

            return Ok(response);
        }

        // GET: api/booking
        [HttpGet]
        [Authorize(Roles = "Moderator,Editor")]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await bookingRepository.GetAllAsync();
            var response = bookings.Select(b => MapToDto(b)).ToList();

            return Ok(response);
        }

        // GET: api/booking/{id}
        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetBookingById([FromRoute] Guid id)
        {
            var booking = await bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Check if user owns the booking or is admin/moderator
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);

            if (booking.UserId != userId && !userRoles.Contains("Moderator") && !userRoles.Contains("Editor"))
            {
                return Forbid();
            }

            var response = MapToDto(booking);
            return Ok(response);
        }

        // FestivalFusion.API/Controllers/BookingController.cs
        // Update the CreateBooking method

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequestDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userEmail))
            {
                return Unauthorized();
            }

            // Verify festival exists
            var festival = await festivalRepository.GetByIdAsync(request.FestivalId);
            if (festival == null)
            {
                return NotFound("Festival not found");
            }

            // Calculate price based on ticket type
            decimal ticketPrice = request.TicketType.ToLower() switch
            {
                "standard" => 50m,
                "vip" => 150m,
                "premium" => 250m,
                "early bird" => 40m,
                _ => 50m
            };

            var booking = new Booking
            {
                FestivalId = request.FestivalId,
                // FIX: Convert 0 to null for PerformanceId
                PerformanceId = request.PerformanceId == 0 ? null : request.PerformanceId,
                UserId = userId,
                UserEmail = userEmail,
                NumberOfTickets = request.NumberOfTickets,
                TicketType = request.TicketType,
                TotalPrice = ticketPrice * request.NumberOfTickets,
                BookingDate = DateTime.UtcNow,
                BookingStatus = "Confirmed",
                PaymentStatus = "Pending"
            };

            booking = await bookingRepository.CreateAsync(booking);

            // Reload with navigation properties
            booking = await bookingRepository.GetByIdAsync(booking.BookingId);

            var response = MapToDto(booking);

            return CreatedAtAction(nameof(GetBookingById), new { id = booking.BookingId }, response);
        }

        // PUT: api/booking/{id}
        [HttpPut("{id:Guid}")]
        public async Task<IActionResult> UpdateBooking([FromRoute] Guid id, [FromBody] UpdateBookingRequestDto request)
        {
            var booking = await bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Check if user owns the booking
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (booking.UserId != userId)
            {
                return Forbid();
            }

            // Recalculate price
            decimal ticketPrice = request.TicketType.ToLower() switch
            {
                "standard" => 50m,
                "vip" => 150m,
                "premium" => 250m,
                "early bird" => 40m,
                _ => 50m
            };

            booking.NumberOfTickets = request.NumberOfTickets;
            booking.TicketType = request.TicketType;
            booking.TotalPrice = ticketPrice * request.NumberOfTickets;

            booking = await bookingRepository.UpdateAsync(booking);

            // Reload with navigation properties
            booking = await bookingRepository.GetByIdAsync(booking.BookingId);

            var response = MapToDto(booking);

            return Ok(response);
        }

        // DELETE: api/booking/{id}
        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> CancelBooking([FromRoute] Guid id)
        {
            var booking = await bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Check if user owns the booking
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (booking.UserId != userId)
            {
                return Forbid();
            }

            booking.BookingStatus = "Cancelled";
            booking.PaymentStatus = "Refunded";
            await bookingRepository.UpdateAsync(booking);

            return Ok(new { Message = "Booking cancelled successfully" });
        }

        // GET: api/booking/festival/{festivalId}
        [HttpGet("festival/{festivalId:int}")]
        [Authorize(Roles = "Moderator,Editor")]
        public async Task<IActionResult> GetBookingsByFestival([FromRoute] int festivalId)
        {
            var bookings = await bookingRepository.GetBookingsByFestivalIdAsync(festivalId);
            var response = bookings.Select(b => MapToDto(b)).ToList();

            return Ok(response);
        }

        // Helper method to map Booking to BookingDto
        private BookingDto MapToDto(Booking booking)
        {
            return new BookingDto
            {
                BookingId = booking.BookingId,
                FestivalId = booking.FestivalId,
                FestivalName = booking.Festival?.FestivalName ?? string.Empty,
                PerformanceId = booking.PerformanceId,
                PerformanceTitle = booking.Performance?.PerformanceTitle, // Now using the correct property
                ArtistName = booking.Performance?.Artist?.Name, // Using Artist.Name (not ArtistName)
                UserId = booking.UserId,
                UserEmail = booking.UserEmail,
                NumberOfTickets = booking.NumberOfTickets,
                TicketType = booking.TicketType,
                TotalPrice = booking.TotalPrice,
                BookingDate = booking.BookingDate,
                BookingStatus = booking.BookingStatus,
                PaymentStatus = booking.PaymentStatus,
                FestivalStartDate = booking.Festival?.StartDate ?? DateTime.MinValue,
                FestivalEndDate = booking.Festival?.EndDate ?? DateTime.MinValue
            };
        }
    }
}