using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEEE.Data;
using PortfolioEEE.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace PortfolioEEE.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ===== DASHBOARD =====
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.ProjectCount = await _db.Projects.CountAsync();
            ViewBag.BlogCount = await _db.BlogPosts.CountAsync();
            ViewBag.MessageCount = await _db.ContactMessages.CountAsync(m => !m.IsRead);
            ViewBag.ExperienceCount = await _db.Experiences.CountAsync();
            ViewBag.Messages = await _db.ContactMessages
                                        .OrderByDescending(m => m.SentAt)
                                        .Take(5).ToListAsync();
            return View();
        }

        // ===== PROFIL =====
        public async Task<IActionResult> Profile()
        {
            var profile = await _db.SiteProfiles.FirstOrDefaultAsync()
                          ?? new SiteProfile();
            return View(profile);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(SiteProfile model, IFormFile? profilePhoto, IFormFile? aboutPhoto, IFormFile? heroBackground)
        {
            var existing = await _db.SiteProfiles.FirstOrDefaultAsync();

            if (profilePhoto != null) model.ProfilePhotoPath = await SaveImage(profilePhoto, "profile");
            if (aboutPhoto != null) model.AboutPhotoPath = await SaveImage(aboutPhoto, "about");
            if (heroBackground != null) model.HeroBackgroundPath = await SaveImage(heroBackground, "hero");

            if (existing == null)
            {
                // Conserver les anciens chemins si pas de nouvelle photo
                if (profilePhoto == null) model.ProfilePhotoPath = null;
                if (aboutPhoto == null) model.AboutPhotoPath = null;
                if (heroBackground == null) model.HeroBackgroundPath = null;
                _db.SiteProfiles.Add(model);
            }
            else
            {
                existing.FullName = model.FullName;
                existing.Title = model.Title;
                existing.Bio = model.Bio;
                existing.Email = model.Email;
                existing.GitHubUrl = model.GitHubUrl;
                existing.LinkedInUrl = model.LinkedInUrl;
                existing.Location = model.Location;
                if (profilePhoto != null) existing.ProfilePhotoPath = model.ProfilePhotoPath;
                if (aboutPhoto != null) existing.AboutPhotoPath = model.AboutPhotoPath;
                if (heroBackground != null) existing.HeroBackgroundPath = model.HeroBackgroundPath;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Profil mis à jour avec succès !";
            return RedirectToAction(nameof(Profile));
        }

        // ===== PROJETS =====
        public async Task<IActionResult> Projects()
        {
            var projects = await _db.Projects.OrderBy(p => p.Order).ToListAsync();
            return View(projects);
        }

        public IActionResult CreateProject() => View(new Project());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProject(Project model, IFormFile? image)
        {
            if (image != null) model.ImagePath = await SaveImage(image, "projects");
            model.CreatedAt = DateTime.UtcNow;
            _db.Projects.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Projet ajouté !";
            return RedirectToAction(nameof(Projects));
        }

        public async Task<IActionResult> EditProject(int id)
        {
            var p = await _db.Projects.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProject(Project model, IFormFile? image)
        {
            var existing = await _db.Projects.FindAsync(model.Id);
            if (existing == null) return NotFound();

            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.Technologies = model.Technologies;
            existing.GitHubUrl = model.GitHubUrl;
            existing.LiveUrl = model.LiveUrl;
            existing.IsFeatured = model.IsFeatured;
            existing.Order = model.Order;
            if (image != null) existing.ImagePath = await SaveImage(image, "projects");

            await _db.SaveChangesAsync();
            TempData["Success"] = "Projet mis à jour !";
            return RedirectToAction(nameof(Projects));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var p = await _db.Projects.FindAsync(id);
            if (p != null) { _db.Projects.Remove(p); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Projet supprimé.";
            return RedirectToAction(nameof(Projects));
        }

        // ===== EXPÉRIENCES =====
        public async Task<IActionResult> Experiences()
        {
            var list = await _db.Experiences.OrderBy(e => e.Order).ToListAsync();
            return View(list);
        }

        public IActionResult CreateExperience() => View(new Experience());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExperience(Experience model)
        {
            _db.Experiences.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Expérience ajoutée !";
            return RedirectToAction(nameof(Experiences));
        }

        public async Task<IActionResult> EditExperience(int id)
        {
            var e = await _db.Experiences.FindAsync(id);
            if (e == null) return NotFound();
            return View(e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditExperience(Experience model)
        {
            var existing = await _db.Experiences.FindAsync(model.Id);
            if (existing == null) return NotFound();
            existing.Title = model.Title;
            existing.Company = model.Company;
            existing.Description = model.Description;
            existing.Location = model.Location;
            existing.StartDate = model.StartDate;
            existing.EndDate = model.EndDate;
            existing.IsCurrent = model.IsCurrent;
            existing.Order = model.Order;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Expérience mise à jour !";
            return RedirectToAction(nameof(Experiences));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExperience(int id)
        {
            var e = await _db.Experiences.FindAsync(id);
            if (e != null) { _db.Experiences.Remove(e); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Experiences));
        }

        // ===== BLOG =====
        public async Task<IActionResult> Blog()
        {
            var posts = await _db.BlogPosts.OrderByDescending(b => b.PublishedAt).ToListAsync();
            return View(posts);
        }

        public IActionResult CreatePost() => View(new BlogPost());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(BlogPost model, IFormFile? cover)
        {
            if (cover != null) model.CoverImagePath = await SaveImage(cover, "blog");
            model.PublishedAt = DateTime.UtcNow;
            _db.BlogPosts.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Article publié !";
            return RedirectToAction(nameof(Blog));
        }

        public async Task<IActionResult> EditPost(int id)
        {
            var p = await _db.BlogPosts.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost(BlogPost model, IFormFile? cover)
        {
            var existing = await _db.BlogPosts.FindAsync(model.Id);
            if (existing == null) return NotFound();
            existing.Title = model.Title;
            existing.Content = model.Content;
            existing.Excerpt = model.Excerpt;
            existing.Category = model.Category;
            existing.IsPublished = model.IsPublished;
            if (cover != null) existing.CoverImagePath = await SaveImage(cover, "blog");
            await _db.SaveChangesAsync();
            TempData["Success"] = "Article mis à jour !";
            return RedirectToAction(nameof(Blog));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            var p = await _db.BlogPosts.FindAsync(id);
            if (p != null) { _db.BlogPosts.Remove(p); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Blog));
        }

        // ===== MESSAGES =====
        public async Task<IActionResult> Messages()
        {
            var messages = await _db.ContactMessages
                .OrderByDescending(m => m.SentAt).ToListAsync();
            return View(messages);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var m = await _db.ContactMessages.FindAsync(id);
            if (m != null) { m.IsRead = true; await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Messages));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var m = await _db.ContactMessages.FindAsync(id);
            if (m != null) { _db.ContactMessages.Remove(m); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Messages));
        }

        // ===== HELPER : SAUVEGARDE IMAGE =====
        private async Task<string> SaveImage(IFormFile file, string folder)
        {
            var uploadsPath = Path.Combine(_env.WebRootPath, "images", folder);
            Directory.CreateDirectory(uploadsPath);

            // Toujours sauvegarder en .jpg
            var fileName = $"{Guid.NewGuid()}.jpg";
            var filePath = Path.Combine(uploadsPath, fileName);

            using var image = await Image.LoadAsync(file.OpenReadStream());

            var (maxW, maxH) = folder switch
            {
                "profile" => (600, 800),
                "about" => (600, 800),
                "hero" => (1920, 1080),
                "projects" => (800, 600),
                "blog" => (800, 450),
                _ => (1200, 900)
            };

            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(maxW, maxH),
                Mode = ResizeMode.Max
            }));

            await image.SaveAsJpegAsync(filePath);

            return $"/images/{folder}/{fileName}";
        }
    }
}