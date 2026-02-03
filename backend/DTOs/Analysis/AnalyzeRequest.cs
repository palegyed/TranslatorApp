using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Analysis
{
    public class AnalyzeRequest
    {
        [MinLength(1, ErrorMessage = "Legalább egy fordítást meg kell adni.")]
        public List<int> TranslationIds { get; set; } = new();

        [Required(ErrorMessage = "A referencia fordító megadása kötelező.")]
        public string ReferenceTranslatorName { get; set; } = string.Empty;
    }
}