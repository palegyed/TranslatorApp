using System.Security.Claims;
using Backend.DTOs.Analysis;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyzeController : ControllerBase
    {
        private readonly ITranslationAnalysisService _analysisService;

        public AnalyzeController(ITranslationAnalysisService analysisService)
        {
            _analysisService = analysisService;
        }

        [HttpPost]
        public async Task<IActionResult> AnalyzeTranslations([FromBody] AnalyzeRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var isAdmin = User.IsInRole("Admin");

            try
            {
                var result = await _analysisService.AnalyzeAsync(userId, request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAnalyses()
        {
            var result = await _analysisService.GetAllAnalysesAsync();
            return Ok(result);
        }

        [HttpGet("mine")]
        public async Task<IActionResult> GetMyAnalyses()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _analysisService.GetUserAnalysesAsync(userId);
            return Ok(result);
        }

        [HttpDelete("by-translation/{translationId}")]
        public async Task<IActionResult> DeleteAnalysesByTranslation(int translationId, [FromQuery] string referenceTranslator)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            try
            {
                await _analysisService.DeleteAnalysesByTranslationIdAsync(translationId, referenceTranslator, userId);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }
    }
}
