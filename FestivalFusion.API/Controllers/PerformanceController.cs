using FestivalFusion.API.Modals.Domain;
using FestivalFusion.API.Models.DTO;
using FestivalFusion.API.Models.DTO.Performance;
using FestivalFusion.API.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FestivalFusion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerformanceController : ControllerBase
    {
        private readonly IPerformanceRepository performanceRepository;

        public PerformanceController(IPerformanceRepository performanceRepository)
        {
            this.performanceRepository = performanceRepository;
        }

        [HttpPost]
        [Authorize(Roles = "Writer,Editor,Moderator")]
        public async Task<IActionResult> CreatePerformance(CreatePerformanceRequestDto request)
        {
            var performance = new Performance
            {
                FestivalId = request.FestivalId,
                ArtistId = request.ArtistId,
                PerformanceDate = request.PerformanceDate,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Stage = request.Stage,
                AvailableTickets = request.AvailableTickets,
                TicketPrice = request.TicketPrice
            };

            await performanceRepository.CreateAsync(performance);

            var created = await performanceRepository.GetByIdAsync(performance.PerformanceId);

            var response = new PerformanceDto
            {
                PerformanceId = created.PerformanceId,
                FestivalId = created.FestivalId,
                FestivalName = created.Festival?.FestivalName,
                ArtistId = created.ArtistId,
                ArtistName = created.Artist?.Name,
                PerformanceDate = created.PerformanceDate,
                StartTime = created.StartTime,
                EndTime = created.EndTime,
                Stage = created.Stage,
                AvailableTickets = created.AvailableTickets,
                TicketPrice = created.TicketPrice
            };

            return Ok(response);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllPerformances()
        {
            var performances = await performanceRepository.GetAllAsync();

            var response = performances.Select(p => new PerformanceDto
            {
                PerformanceId = p.PerformanceId,
                FestivalId = p.FestivalId,
                FestivalName = p.Festival?.FestivalName,
                ArtistId = p.ArtistId,
                ArtistName = p.Artist?.Name,
                PerformanceDate = p.PerformanceDate,
                StartTime = p.StartTime,
                EndTime = p.EndTime,
                Stage = p.Stage,
                AvailableTickets = p.AvailableTickets,
                TicketPrice = p.TicketPrice
            }).ToList();

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetPerformanceById(int id)
        {
            var performance = await performanceRepository.GetByIdAsync(id);
            if (performance == null) return NotFound();

            var response = new PerformanceDto
            {
                PerformanceId = performance.PerformanceId,
                FestivalId = performance.FestivalId,
                FestivalName = performance.Festival?.FestivalName,
                ArtistId = performance.ArtistId,
                ArtistName = performance.Artist?.Name,
                PerformanceDate = performance.PerformanceDate,
                StartTime = performance.StartTime,
                EndTime = performance.EndTime,
                Stage = performance.Stage,
                AvailableTickets = performance.AvailableTickets,
                TicketPrice = performance.TicketPrice
            };

            return Ok(response);
        }

        [HttpGet("festival/{festivalId:int}")]
        [Authorize]
        public async Task<IActionResult> GetPerformancesByFestival(int festivalId)
        {
            var performances = await performanceRepository.GetByFestivalIdAsync(festivalId);

            var response = performances.Select(p => new PerformanceDto
            {
                PerformanceId = p.PerformanceId,
                FestivalId = p.FestivalId,
                FestivalName = p.Festival?.FestivalName,
                ArtistId = p.ArtistId,
                ArtistName = p.Artist?.Name,
                PerformanceDate = p.PerformanceDate,
                StartTime = p.StartTime,
                EndTime = p.EndTime,
                Stage = p.Stage,
                AvailableTickets = p.AvailableTickets,
                TicketPrice = p.TicketPrice
            }).ToList();

            return Ok(response);
        }

        [HttpGet("artist/{artistId:int}")]
        [Authorize]
        public async Task<IActionResult> GetPerformancesByArtist(int artistId)
        {
            var performances = await performanceRepository.GetByArtistIdAsync(artistId);

            var response = performances.Select(p => new PerformanceDto
            {
                PerformanceId = p.PerformanceId,
                FestivalId = p.FestivalId,
                FestivalName = p.Festival?.FestivalName,
                ArtistId = p.ArtistId,
                ArtistName = p.Artist?.Name,
                PerformanceDate = p.PerformanceDate,
                StartTime = p.StartTime,
                EndTime = p.EndTime,
                Stage = p.Stage,
                AvailableTickets = p.AvailableTickets,
                TicketPrice = p.TicketPrice
            }).ToList();

            return Ok(response);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Writer,Editor,Moderator")]
        public async Task<IActionResult> UpdatePerformance(int id, UpdatePerformanceRequestDto request)
        {
            var performance = new Performance
            {
                PerformanceId = id,
                PerformanceDate = request.PerformanceDate,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Stage = request.Stage,
                AvailableTickets = request.AvailableTickets,
                TicketPrice = request.TicketPrice
            };

            var updated = await performanceRepository.UpdateAsync(performance);
            if (updated == null) return NotFound();

            var result = await performanceRepository.GetByIdAsync(id);

            var response = new PerformanceDto
            {
                PerformanceId = result.PerformanceId,
                FestivalId = result.FestivalId,
                FestivalName = result.Festival?.FestivalName,
                ArtistId = result.ArtistId,
                ArtistName = result.Artist?.Name,
                PerformanceDate = result.PerformanceDate,
                StartTime = result.StartTime,
                EndTime = result.EndTime,
                Stage = result.Stage,
                AvailableTickets = result.AvailableTickets,
                TicketPrice = result.TicketPrice
            };

            return Ok(response);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Editor")]
        public async Task<IActionResult> DeletePerformance(int id)
        {
            var performance = await performanceRepository.DeleteAsync(id);
            if (performance == null) return NotFound();

            return Ok(new { message = "Performance deleted successfully" });
        }
    }
}
