using System.ComponentModel.DataAnnotations;

namespace PortfolioEEE.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [Required, MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public string? Excerpt { get; set; }

        public string? Category { get; set; }

        public string? CoverImagePath { get; set; }

        public bool IsPublished { get; set; }

        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    }
}