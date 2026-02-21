using Microsoft.AspNetCore.Identity;

namespace FestivalFusion.API.Models.Domain
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public SubscriptionType SubscriptionType { get; set; } = SubscriptionType.Basic;
        public int AvailableTickets { get; set; } = 5;
        public DateTime SubscriptionStartDate { get; set; } = DateTime.UtcNow;
        public DateTime? SubscriptionEndDate { get; set; }
    }

    public enum SubscriptionType
    {
        Basic = 0,
        Premium = 1
    }
}
