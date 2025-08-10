namespace MoodBoost.API.Models
{
    public class Quote
    {
        public int Id { get; set; }
        public string? Text { get; set; }

        public int MoodId { get; set; }
        public Mood? Mood { get; set; }
    }
}
