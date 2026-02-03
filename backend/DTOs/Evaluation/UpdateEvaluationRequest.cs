using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Evaluation
{
    public class UpdateEvaluationRequest
    {
        [Range(1, 5, ErrorMessage = "Az értékelésnek 1 és 5 között kell lennie.")]
        public int? Rating { get; set; }
        
        public string? Comment { get; set; }
    }
}