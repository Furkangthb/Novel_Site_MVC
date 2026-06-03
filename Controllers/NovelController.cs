using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovelSiteMVC.Data;
using NovelSiteMVC.Models;
using NovelSiteMVC.Services;

namespace NovelSiteMVC.Controllers
{
    public class NovelController : Controller
    {
        private readonly AppDbContext _context;
        private readonly NovelCoverService _coverService;

        public NovelController(AppDbContext context, NovelCoverService coverService)
        {
            _context = context;
            _coverService = coverService;
        }

        private bool IsLoggedIn() => HttpContext.Session.GetString("Username") != null;
        private string? CurrentRole() => HttpContext.Session.GetString("Role");
        private int? CurrentAuthorId() => HttpContext.Session.GetInt32("AuthorId");

        public IActionResult Index(string? search, string? genre, string? status)
        {
            var query = _context.Novels
                .Include(n => n.Author)
                .Include(n => n.Chapters)
                .Include(n => n.Reviews)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(n => n.Title.Contains(search) || n.Author.FullName.Contains(search));
            if (!string.IsNullOrEmpty(genre))
                query = query.Where(n => n.Genre == genre);
            if (!string.IsNullOrEmpty(status))
                query = query.Where(n => n.Status == status);

            ViewBag.Search = search;
            ViewBag.Genre = genre;
            ViewBag.Status = status;
            ViewBag.Genres = _context.Novels.Select(n => n.Genre).Distinct().ToList();

            return View(query.OrderByDescending(n => n.CreatedAt).ToList());
        }

        public IActionResult Details(int id)
        {
            var novel = _context.Novels
                .Include(n => n.Author)
                .Include(n => n.Chapters.OrderBy(c => c.ChapterNumber))
                .Include(n => n.Reviews)
                .FirstOrDefault(n => n.Id == id);

            if (novel == null) return NotFound();
            return View(novel);
        }

        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (CurrentRole() != "Author") return RedirectToAction("Index");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Novel novel, IFormFile? coverImage)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (CurrentRole() != "Author") return RedirectToAction("Index");

            var coverError = _coverService.Validate(coverImage);
            if (coverError != null)
                ModelState.AddModelError(string.Empty, coverError);

            if (ModelState.IsValid)
            {
                novel.AuthorId = CurrentAuthorId()!.Value;
                novel.CreatedAt = DateTime.Now;
                _context.Novels.Add(novel);
                await _context.SaveChangesAsync();

                novel.CoverImagePath = await _coverService.SaveAsync(coverImage, novel.Id, null);
                if (novel.CoverImagePath != null)
                    await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(novel);
        }

        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var novel = _context.Novels.Find(id);
            if (novel == null) return NotFound();

            if (CurrentRole() != "Author" || novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Details", new { id });

            return View(novel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Novel novel, IFormFile? coverImage)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var existing = _context.Novels.Find(novel.Id);
            if (existing == null) return NotFound();

            if (CurrentRole() != "Author" || existing.AuthorId != CurrentAuthorId())
                return RedirectToAction("Details", new { id = novel.Id });

            var coverError = _coverService.Validate(coverImage);
            if (coverError != null)
                ModelState.AddModelError(string.Empty, coverError);

            if (ModelState.IsValid)
            {
                existing.Title = novel.Title;
                existing.Description = novel.Description;
                existing.Genre = novel.Genre;
                existing.Status = novel.Status;
                existing.CoverImagePath = await _coverService.SaveAsync(coverImage, existing.Id, existing.CoverImagePath);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", new { id = novel.Id });
            }

            novel.CoverImagePath = existing.CoverImagePath;
            return View(novel);
        }

        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var novel = _context.Novels.Include(n => n.Author).FirstOrDefault(n => n.Id == id);
            if (novel == null) return NotFound();

            if (CurrentRole() != "Author" || novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Details", new { id });

            return View(novel);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var novel = _context.Novels.Find(id);
            if (novel == null) return NotFound();

            if (CurrentRole() != "Author" || novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Index");

            _coverService.DeletePhysicalFile(novel.CoverImagePath);
            _context.Novels.Remove(novel);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddReview(int novelId, string reviewerName, string comment, int rating)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var review = new Review
            {
                NovelId = novelId,
                ReviewerName = reviewerName,
                Comment = comment,
                Rating = rating,
                CreatedAt = DateTime.Now
            };
            _context.Reviews.Add(review);
            _context.SaveChanges();
            return RedirectToAction("Details", new { id = novelId });
        }
    }
}
