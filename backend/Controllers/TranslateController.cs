using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Backend.DTOs.Translation;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TranslateController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITranslationService _translationService;
        private readonly ITranslationManagementService _translationManager;
        public TranslateController(AppDbContext context, ITranslationService translationService, ITranslationManagementService translationManager)
        {
            _context = context;
            _translationService = translationService;
            _translationManager = translationManager;
        }

        [HttpPost("translate")]
        public async Task<IActionResult> TranslateText([FromBody] TranslationRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            try
            {
                var result = await _translationManager.TranslateAndSaveAsync(userId, request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fordítási hiba: {ex.Message}");
            }
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetOwnTranslations()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim);
            var translations = await _translationManager.GetUserTranslationsAsync(userId);
            return Ok(translations);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTranslationsForAdmin()
        {
            var result = await _translationManager.GetAllTranslationsForAdminAsync();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTranslation(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            try
            {
                await _translationManager.DeleteTranslationAsync(id, userId);
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}