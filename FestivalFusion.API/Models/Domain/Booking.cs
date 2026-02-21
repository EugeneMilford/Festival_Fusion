// FestivalFusion.API/Modals/Domain/Booking.cs
namespace FestivalFusion.API.Modals.Domain
{
    public class Booking
    {
        public Guid BookingId { get; set; }
        public int FestivalId { get; set; }
        public int? PerformanceId { get; set; }
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public int NumberOfTickets { get; set; }
        public string TicketType { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime BookingDate { get; set; }
        public string BookingStatus { get; set; }
        public string PaymentStatus { get; set; }

        // Navigation Properties
        public Festival Festival { get; set; }
        public Performance? Performance { get; set; }
        // REMOVED: public ApplicationUser User { get; set; } - Different database
    }
}
