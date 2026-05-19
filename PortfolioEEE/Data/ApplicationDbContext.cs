using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortfolioEEE.Models;

namespace PortfolioEEE.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<SiteProfile> SiteProfiles { get; set; }
    }
}