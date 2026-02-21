namespace FestivalFusion.API.Models.DTO.Subscription
{
    public class SubscriptionDto
    {
        public string SubscriptionType { get; set; }
        public int AvailableTickets { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
    }
}
