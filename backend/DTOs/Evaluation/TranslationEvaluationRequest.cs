using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Evaluation
{
    public class TranslationEvaluationRequest
    {
        [Required(ErrorMessage = "A fordítás azonosító megadása kötelező.")]
        public int TranslationId { get; set; }

        [Required(ErrorMessage = "A fordító nevének megadása kötelező.")]
        public string? TranslatorName { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Az értékelésnek 1 és 5 között kell lennie.")]
        public int? Rating { get; set; }
        
        public string? Comment { get; set; }
    }
}