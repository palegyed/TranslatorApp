using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TranslatorsController : ControllerBase
    {
        private readonly ITranslatorService _translatorService;

        public TranslatorsController(ITranslatorService translatorService)
        {
            _translatorService = translatorService;
        }

        [HttpGet("{id}/feedbacks")]
        public async Task<IActionResult> GetFeedbacksForTranslator(int id)
        {
            var result = await _translatorService.GetWithFeedbacksByIdAsync(id);
            return result != null ? Ok(result) : NotFound("A megadott fordító nem található.");
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetTranslatorStatistics()
        {
            var result = await _translatorService.GetStatisticsAsync();
            return Ok(result);
        }

        [HttpGet("{id}/rating-distribution")]
        public async Task<IActionResult> GetRatingDistributionForTranslator(int id)
        {
            var result = await _translatorService.GetRatingDistributionByIdAsync(id);
            return result != null ? Ok(result) : NotFound("A fordító nem található.");
        }
    }
}