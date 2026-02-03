namespace Backend.Models
{
    public class Translator
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}