namespace FestivalFusion.API.Models.DTO.Subscription
{
    public class SubscriptionDetailsDto
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string SubscriptionType { get; set; }
        public int AvailableTickets { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public bool IsActive { get; set; }
        public int DaysRemaining { get; set; }
    }
}
