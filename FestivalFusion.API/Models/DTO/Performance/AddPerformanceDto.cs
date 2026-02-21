namespace FestivalFusion.API.Models.DTO.Performance
{
    public class CreatePerformanceRequestDto
    {
        public int FestivalId { get; set; }
        public int ArtistId { get; set; }
        public DateTime PerformanceDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Stage { get; set; }
        public int AvailableTickets { get; set; }
        public decimal TicketPrice { get; set; }
    }
}
