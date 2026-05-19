using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEEE.Data;
using PortfolioEEE.Models;

namespace PortfolioEEE.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // Profil principal
            var profile = await _db.SiteProfiles.FirstOrDefaultAsync();

            // Projets mis en avant (max 6)
            var projects = await _db.Projects
                .Where(p => p.IsFeatured)
                .OrderBy(p => p.Order)
                .Take(6)
                .ToListAsync();

            // Expériences triées
            var experiences = await _db.Experiences
                .OrderBy(e => e.Order)
                .ToListAsync();

            // Articles publiés récents (max 3)
            var posts = await _db.BlogPosts
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.PublishedAt)
                .Take(3)
                .ToListAsync();

            // Si aucun profil en base, on en crée un par défaut
            if (profile == null)
            {
                profile = new SiteProfile
                {
                    FullName = "Emmanuel Essama Engong",
                    Title = "Ingénieur Génie Logiciel & Bases de données",
                    Bio = "Passionné par le développement .NET, je conçois des APIs robustes, " +
                            "des architectures cloud-native et des solutions enterprise avec C#, Azure et Docker.",
                    Location = "Yaoundé, Cameroun",
                    Email = "essamaemmanuel426@gmail.com"
                };
            }

            // On passe tout à la vue via ViewBag
            ViewBag.Profile = profile;
            ViewBag.Projects = projects;
            ViewBag.Experiences = experiences;
            ViewBag.Posts = posts;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage contactForm)
        {
            if (ModelState.IsValid)
            {
                contactForm.SentAt = DateTime.UtcNow;
                contactForm.IsRead = false;
                _db.ContactMessages.Add(contactForm);
                await _db.SaveChangesAsync();
                TempData["ContactSuccess"] = "Votre message a bien été envoyé !";
            }
            else
            {
                TempData["ContactError"] = "Veuillez remplir tous les champs correctement.";
            }
            return RedirectToAction("Index", "Home", new { _anchor = "contact" });
        }

        [Route("Home/HttpError/{code}")]
        public IActionResult HttpError(int code)
        {
            Response.StatusCode = code;
            if (code == 404)
                return View("Error404");
            return View("Error");
        }
    }
}