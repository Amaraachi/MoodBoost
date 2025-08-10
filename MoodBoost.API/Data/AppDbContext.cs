using Microsoft.EntityFrameworkCore;
using MoodBoost.API.Models;

namespace MoodBoost.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Mood> Moods { get; set; }
        public DbSet<Quote> Quotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed moods
            modelBuilder.Entity<Mood>().HasData(
                new Mood { Id = 1, Name = "Happy", Emoji = "😊" },
                new Mood { Id = 2, Name = "Sad", Emoji = "😢" },
                new Mood { Id = 3, Name = "Motivated", Emoji = "💪" }
            );

            // Seed quotes for each mood
            modelBuilder.Entity<Quote>().HasData(
                // Happy quotes
                new Quote { Id = 1, Text = "Happiness is a choice you make every day.", MoodId = 1 },
                new Quote { Id = 2, Text = "Smile — it’s contagious!", MoodId = 1 },
                new Quote { Id = 3, Text = "Enjoy the little things.", MoodId = 1 },
                new Quote { Id = 4, Text = "Every day may not be good, but there’s something good in every day.", MoodId = 1 },
                new Quote { Id = 5, Text = "Choose joy over worry.", MoodId = 1 },

                // Sad quotes
                new Quote { Id = 6, Text = "This too shall pass.", MoodId = 2 },
                new Quote { Id = 7, Text = "Crying is a sign of strength, not weakness.", MoodId = 2 },
                new Quote { Id = 8, Text = "Even the darkest night will end and the sun will rise.", MoodId = 2 },
                new Quote { Id = 9, Text = "It’s okay to not be okay.", MoodId = 2 },
                new Quote { Id = 10, Text = "Your feelings are valid.", MoodId = 2 },

                // Motivated quotes
                new Quote { Id = 11, Text = "Push yourself, because no one else is going to do it for you.", MoodId = 3 },
                new Quote { Id = 12, Text = "Dream it. Wish it. Do it.", MoodId = 3 },
                new Quote { Id = 13, Text = "Great things never come from comfort zones.", MoodId = 3 },
                new Quote { Id = 14, Text = "Success doesn’t just find you. You have to go out and get it.", MoodId = 3 },
                new Quote { Id = 15, Text = "Don’t stop until you’re proud.", MoodId = 3 }
            );
        }
    }
}
