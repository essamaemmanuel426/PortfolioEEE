using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEEE.Data;

namespace PortfolioEEE.Controllers
{
    public class BlogController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BlogController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Liste des articles publiés
        public async Task<IActionResult> Index()
        {
            var posts = await _db.BlogPosts
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.PublishedAt)
                .ToListAsync();
            return View(posts);
        }

        // Détail d'un article
        public async Task<IActionResult> Details(int id)
        {
            var post = await _db.BlogPosts
                .FirstOrDefaultAsync(b => b.Id == id && b.IsPublished);
            if (post == null) return NotFound();

            // Articles récents pour la sidebar
            ViewBag.RecentPosts = await _db.BlogPosts
                .Where(b => b.IsPublished && b.Id != id)
                .OrderByDescending(b => b.PublishedAt)
                .Take(3)
                .ToListAsync();

            return View(post);
        }
    }
}