using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.DTOs.Translation
{
    public class TranslationRequest
    {
        [Required(ErrorMessage = "A szöveg megadása kötelező.")]
        [MinLength(2, ErrorMessage = "A szöveg túl rövid.")]
        public string Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "A forrásnyelv megadása kötelező.")]
        public string SourceLanguage { get; set; } = "en";

        [Required(ErrorMessage = "A célnyelv megadása kötelező.")]
        public string TargetLanguage { get; set; } = "hu";
        
        public bool UseChatGpt { get; set; } = false;
        public bool UseGoogle { get; set; } = false;
        public bool UseDeepL { get; set; } = false;
        [JsonPropertyName("useMicrosoft")]
        public bool UseMicrosoft { get; set; } = false;
    }
}