using Backend.DTOs.User;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserStatisticsService _userStats;

        public UsersController(IUserStatisticsService userStats)
        {
            _userStats = userStats;
        }

        [HttpGet("me/feedbacks/statistics")]
        public async Task<IActionResult> GetMyStatistics()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var stats = await _userStats.GetUserStatisticsAsync(userId);
            return Ok(stats);
        }

        [HttpGet("me/translations/statistics")]
        public async Task<IActionResult> GetMyTranslationStatistics()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var stats = await _userStats.GetUserTranslationStatisticsAsync(userId);
            return Ok(stats);
        }

        [HttpGet("me/analyses/statistics")]
        public async Task<IActionResult> GetMyAnalysisStatistics()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var stats = await _userStats.GetUserAnalysisStatisticsAsync(userId);
            return Ok(stats);
        }
    }
}