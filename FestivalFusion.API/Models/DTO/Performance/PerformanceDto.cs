namespace FestivalFusion.API.Models.DTO.Performance
{
    public class PerformanceDto
    {
        public int PerformanceId { get; set; }
        public int FestivalId { get; set; }
        public string FestivalName { get; set; }
        public int ArtistId { get; set; }
        public string ArtistName { get; set; }
        public DateTime PerformanceDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Stage { get; set; }
        public int AvailableTickets { get; set; }
        public decimal TicketPrice { get; set; }
    }
}
