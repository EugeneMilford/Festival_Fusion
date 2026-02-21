namespace FestivalFusion.API.Models.DTO.Booking
{
    public class CreateBookingRequestDto
    {
        public int FestivalId { get; set; } 
        public int? PerformanceId { get; set; } 
        public int NumberOfTickets { get; set; }
        public string TicketType { get; set; }
    }
}
