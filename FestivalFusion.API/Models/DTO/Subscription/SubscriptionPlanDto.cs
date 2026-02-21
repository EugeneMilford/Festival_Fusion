namespace FestivalFusion.API.Models.DTO.Subscription
{
    public class SubscriptionPlanDto
    {
        public string PlanName { get; set; }
        public int TicketsIncluded { get; set; }
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public List<string> Features { get; set; }
    }
}
