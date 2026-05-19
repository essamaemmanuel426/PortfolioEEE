using System.ComponentModel.DataAnnotations;

namespace PortfolioEEE.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? Technologies { get; set; }

        public string? GitHubUrl { get; set; }

        public string? LiveUrl { get; set; }

        public string? ImagePath { get; set; }

        public bool IsFeatured { get; set; }

        public int Order { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}