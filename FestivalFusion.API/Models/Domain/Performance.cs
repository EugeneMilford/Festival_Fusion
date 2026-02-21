// FestivalFusion.API/Modals/Domain/Performance.cs
namespace FestivalFusion.API.Modals.Domain
{
    public class Performance
    {
        public int PerformanceId { get; set; }
        public string? PerformanceTitle { get; set; } // Nullable
        public int FestivalId { get; set; }
        public Festival Festival { get; set; }
        public int ArtistId { get; set; }
        public Artist Artist { get; set; }
        public DateTime PerformanceDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Stage { get; set; }
        public int AvailableTickets { get; set; } = 1000;
        public decimal TicketPrice { get; set; }
    }
}