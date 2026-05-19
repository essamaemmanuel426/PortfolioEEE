using System.ComponentModel.DataAnnotations;

namespace PortfolioEEE.Models
{
    public class SiteProfile
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = "Emmanuel Essama Engong";

        public string Title { get; set; } = "Ingénieur Génie Logiciel & Bases de données";

        public string? Bio { get; set; }

        public string? Email { get; set; }

        public string? GitHubUrl { get; set; }

        public string? LinkedInUrl { get; set; }

        public string? Location { get; set; } = "Yaoundé, Cameroun";

        // ===== ZONES PHOTOS MODIFIABLES =====
        public string? ProfilePhotoPath { get; set; }
        public string? HeroBackgroundPath { get; set; }
        public string? AboutPhotoPath { get; set; }
        // =====================================

        public string? CvFilePath { get; set; }
    }
}