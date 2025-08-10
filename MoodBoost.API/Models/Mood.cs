namespace MoodBoost.API.Models
{
    public class Mood
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Emoji { get; set; }

        public ICollection<Quote>? Quotes { get; set; }
    }
}
