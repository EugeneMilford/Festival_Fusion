// FestivalFusion.API/Models/DTO/BookingDto.cs
namespace FestivalFusion.API.Models.DTO
{
    public class BookingDto
    {
        public Guid BookingId { get; set; }
        public int FestivalId { get; set; } 
        public string FestivalName { get; set; }
        public int? PerformanceId { get; set; } 
        public string? PerformanceTitle { get; set; }
        public string? ArtistName { get; set; }
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public int NumberOfTickets { get; set; }
        public string TicketType { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime BookingDate { get; set; }
        public string BookingStatus { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime FestivalStartDate { get; set; }
        public DateTime FestivalEndDate { get; set; }
    }

    public class CreateBookingRequestDto
    {
        public int FestivalId { get; set; } // Changed to int
        public int? PerformanceId { get; set; } // Changed to int
        public int NumberOfTickets { get; set; }
        public string TicketType { get; set; }
    }

    public class UpdateBookingRequestDto
    {
        public int NumberOfTickets { get; set; }
        public string TicketType { get; set; }
    }
}

