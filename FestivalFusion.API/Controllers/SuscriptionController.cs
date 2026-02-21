using FestivalFusion.API.Models.Domain;
using FestivalFusion.API.Models.DTO;
using FestivalFusion.API.Models.DTO.Subscription;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FestivalFusion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;

        public SubscriptionController(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        // GET: /api/subscription
        [HttpGet]
        public async Task<IActionResult> GetMySubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await userManager.FindByIdAsync(userId);

            if (user == null) return Unauthorized();

            var response = new SubscriptionDto
            {
                SubscriptionType = user.SubscriptionType.ToString(),
                AvailableTickets = user.AvailableTickets,
                SubscriptionStartDate = user.SubscriptionStartDate,
                SubscriptionEndDate = user.SubscriptionEndDate
            };

            return Ok(response);
        }

        // GET: /api/subscription/details
        [HttpGet("details")]
        public async Task<IActionResult> GetSubscriptionDetails()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await userManager.FindByIdAsync(userId);

            if (user == null) return Unauthorized();

            var isActive = true;
            var daysRemaining = 0;

            if (user.SubscriptionType == SubscriptionType.Premium && user.SubscriptionEndDate.HasValue)
            {
                var endDate = user.SubscriptionEndDate.Value;
                daysRemaining = (endDate - DateTime.UtcNow).Days;
                isActive = daysRemaining > 0;
            }

            var response = new SubscriptionDetailsDto
            {
                UserId = user.Id,
                Email = user.Email,
                FullName = $"{user.FirstName} {user.LastName}",
                SubscriptionType = user.SubscriptionType.ToString(),
                AvailableTickets = user.AvailableTickets,
                SubscriptionStartDate = user.SubscriptionStartDate,
                SubscriptionEndDate = user.SubscriptionEndDate,
                IsActive = isActive,
                DaysRemaining = daysRemaining
            };

            return Ok(response);
        }

        // GET: /api/subscription/plans
        [HttpGet("plans")]
        [AllowAnonymous]
        public IActionResult GetSubscriptionPlans()
        {
            var plans = new List<SubscriptionPlanDto>
            {
                new SubscriptionPlanDto
                {
                    PlanName = "Basic",
                    TicketsIncluded = 5,
                    Price = 0.00m,
                    DurationInDays = 0,
                    Features = new List<string>
                    {
                        "5 free festival tickets",
                        "Book performances",
                        "View festival schedules",
                        "Basic customer support"
                    }
                },
                new SubscriptionPlanDto
                {
                    PlanName = "Premium",
                    TicketsIncluded = 25,
                    Price = 99.99m,
                    DurationInDays = 365,
                    Features = new List<string>
                    {
                        "25 festival tickets (20 + 5 basic)",
                        "Priority booking",
                        "Exclusive artist meet & greets",
                        "Early access to new festivals",
                        "Premium customer support",
                        "Access to VIP areas",
                        "Valid for 1 year"
                    }
                }
            };

            return Ok(plans);
        }

        // POST: /api/subscription/upgrade
        [HttpPost("upgrade")]
        public async Task<IActionResult> UpgradeSubscription(UpgradeSubscriptionRequestDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await userManager.FindByIdAsync(userId);

            if (user == null) return Unauthorized();

            if (request.SubscriptionType != 0 && request.SubscriptionType != 1)
                return BadRequest("Invalid subscription type. Use 0 for Basic, 1 for Premium");

            var newType = (SubscriptionType)request.SubscriptionType;

            if (user.SubscriptionType == newType)
                return BadRequest($"Already on {newType} subscription");

            // Store old values for response
            var oldType = user.SubscriptionType;
            var oldTickets = user.AvailableTickets;

            user.SubscriptionType = newType;
            user.SubscriptionStartDate = DateTime.UtcNow;

            if (newType == SubscriptionType.Premium)
            {
                // Premium: Add 20 tickets to existing balance
                user.AvailableTickets += 20;
                user.SubscriptionEndDate = DateTime.UtcNow.AddYears(1);
            }
            else
            {
                // Downgrade to Basic: Reset to 5 tickets
                user.AvailableTickets = 5;
                user.SubscriptionEndDate = null;
            }

            await userManager.UpdateAsync(user);

            var response = new SubscriptionDto
            {
                SubscriptionType = user.SubscriptionType.ToString(),
                AvailableTickets = user.AvailableTickets,
                SubscriptionStartDate = user.SubscriptionStartDate,
                SubscriptionEndDate = user.SubscriptionEndDate
            };

            return Ok(new
            {
                message = $"Successfully {(newType == SubscriptionType.Premium ? "upgraded to" : "downgraded to")} {newType} subscription",
                previousSubscription = oldType.ToString(),
                previousTickets = oldTickets,
                newSubscription = response
            });
        }

        // POST: /api/subscription/downgrade
        [HttpPost("downgrade")]
        public async Task<IActionResult> DowngradeSubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await userManager.FindByIdAsync(userId);

            if (user == null) return Unauthorized();

            if (user.SubscriptionType == SubscriptionType.Basic)
                return BadRequest("Already on Basic subscription");

            user.SubscriptionType = SubscriptionType.Basic;
            user.AvailableTickets = 5;
            user.SubscriptionStartDate = DateTime.UtcNow;
            user.SubscriptionEndDate = null;

            await userManager.UpdateAsync(user);

            var response = new SubscriptionDto
            {
                SubscriptionType = user.SubscriptionType.ToString(),
                AvailableTickets = user.AvailableTickets,
                SubscriptionStartDate = user.SubscriptionStartDate,
                SubscriptionEndDate = user.SubscriptionEndDate
            };

            return Ok(new
            {
                message = "Successfully downgraded to Basic subscription",
                subscription = response
            });
        }

        // POST: /api/subscription/renew
        [HttpPost("renew")]
        public async Task<IActionResult> RenewSubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await userManager.FindByIdAsync(userId);

            if (user == null) return Unauthorized();

            if (user.SubscriptionType != SubscriptionType.Premium)
                return BadRequest("Only Premium subscriptions can be renewed");

            // Add 1 year from current end date or now (whichever is later)
            var baseDate = user.SubscriptionEndDate.HasValue && user.SubscriptionEndDate.Value > DateTime.UtcNow
                ? user.SubscriptionEndDate.Value
                : DateTime.UtcNow;

            user.SubscriptionEndDate = baseDate.AddYears(1);
            user.AvailableTickets += 20; // Add another 20 tickets

            await userManager.UpdateAsync(user);

            var response = new SubscriptionDto
            {
                SubscriptionType = user.SubscriptionType.ToString(),
                AvailableTickets = user.AvailableTickets,
                SubscriptionStartDate = user.SubscriptionStartDate,
                SubscriptionEndDate = user.SubscriptionEndDate
            };

            return Ok(new
            {
                message = "Subscription renewed successfully for 1 year",
                subscription = response
            });
        }

        // GET: /api/subscription/check-expiry
        [HttpGet("check-expiry")]
        public async Task<IActionResult> CheckSubscriptionExpiry()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await userManager.FindByIdAsync(userId);

            if (user == null) return Unauthorized();

            if (user.SubscriptionType == SubscriptionType.Basic)
            {
                return Ok(new
                {
                    subscriptionType = "Basic",
                    isExpired = false,
                    message = "Basic subscriptions do not expire"
                });
            }

            var isExpired = user.SubscriptionEndDate.HasValue && user.SubscriptionEndDate.Value < DateTime.UtcNow;
            var daysRemaining = user.SubscriptionEndDate.HasValue
                ? (user.SubscriptionEndDate.Value - DateTime.UtcNow).Days
                : 0;

            // Auto-downgrade if expired
            if (isExpired)
            {
                user.SubscriptionType = SubscriptionType.Basic;
                user.AvailableTickets = 5;
                user.SubscriptionEndDate = null;
                await userManager.UpdateAsync(user);

                return Ok(new
                {
                    subscriptionType = "Basic",
                    isExpired = true,
                    message = "Your Premium subscription has expired and you have been downgraded to Basic",
                    autoDowngraded = true
                });
            }

            return Ok(new
            {
                subscriptionType = user.SubscriptionType.ToString(),
                isExpired = false,
                daysRemaining = daysRemaining,
                expiryDate = user.SubscriptionEndDate,
                message = daysRemaining <= 7
                    ? $"Your subscription expires in {daysRemaining} days"
                    : "Your subscription is active"
            });
        }

        // GET: /api/subscription/all (Admin only)
        [HttpGet("all")]
        [Authorize(Roles = "Editor,Moderator")]
        public async Task<IActionResult> GetAllSubscriptions()
        {
            var users = userManager.Users.ToList();
            var subscriptions = new List<SubscriptionDetailsDto>();

            foreach (var user in users)
            {
                var isActive = true;
                var daysRemaining = 0;

                if (user.SubscriptionType == SubscriptionType.Premium && user.SubscriptionEndDate.HasValue)
                {
                    var endDate = user.SubscriptionEndDate.Value;
                    daysRemaining = (endDate - DateTime.UtcNow).Days;
                    isActive = daysRemaining > 0;
                }

                subscriptions.Add(new SubscriptionDetailsDto
                {
                    UserId = user.Id,
                    Email = user.Email,
                    FullName = $"{user.FirstName} {user.LastName}",
                    SubscriptionType = user.SubscriptionType.ToString(),
                    AvailableTickets = user.AvailableTickets,
                    SubscriptionStartDate = user.SubscriptionStartDate,
                    SubscriptionEndDate = user.SubscriptionEndDate,
                    IsActive = isActive,
                    DaysRemaining = daysRemaining
                });
            }

            return Ok(subscriptions);
        }
    }
}
