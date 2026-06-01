using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovelSiteMVC.Data;
using NovelSiteMVC.Models;

namespace NovelSiteMVC.Controllers
{
    public class ChapterController : Controller
    {
        private readonly AppDbContext _context;

        public ChapterController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsLoggedIn() => HttpContext.Session.GetString("Username") != null;
        private string? CurrentRole() => HttpContext.Session.GetString("Role");
        private int? CurrentAuthorId() => HttpContext.Session.GetInt32("AuthorId");

        public IActionResult Read(int id)
        {
            var chapter = _context.Chapters
                .Include(c => c.Novel)
                .ThenInclude(n => n.Author)
                .FirstOrDefault(c => c.Id == id);

            if (chapter == null) return NotFound();

            var allChapters = _context.Chapters
                .Where(c => c.NovelId == chapter.NovelId)
                .OrderBy(c => c.ChapterNumber)
                .ToList();

            ViewBag.AllChapters = allChapters;
            ViewBag.PrevChapter = allChapters.LastOrDefault(c => c.ChapterNumber < chapter.ChapterNumber);
            ViewBag.NextChapter = allChapters.FirstOrDefault(c => c.ChapterNumber > chapter.ChapterNumber);

            return View(chapter);
        }

        public IActionResult Create(int novelId)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var novel = _context.Novels.Find(novelId);
            if (novel == null) return NotFound();

            if (CurrentRole() != "Author" || novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Details", "Novel", new { id = novelId });

            ViewBag.Novel = novel;
            ViewBag.NovelId = novelId;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Chapter chapter)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var novel = _context.Novels.Find(chapter.NovelId);
            if (novel == null) return NotFound();

            if (CurrentRole() != "Author" || novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Details", "Novel", new { id = chapter.NovelId });

            if (ModelState.IsValid)
            {
                chapter.PublishedAt = DateTime.Now;
                _context.Chapters.Add(chapter);
                _context.SaveChanges();
                return RedirectToAction("Details", "Novel", new { id = chapter.NovelId });
            }

            ViewBag.Novel = novel;
            ViewBag.NovelId = chapter.NovelId;
            return View(chapter);
        }

        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var chapter = _context.Chapters.Include(c => c.Novel).FirstOrDefault(c => c.Id == id);
            if (chapter == null) return NotFound();

            if (CurrentRole() != "Author" || chapter.Novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Read", new { id });

            return View(chapter);
        }

        [HttpPost]
        public IActionResult Edit(Chapter chapter)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var existing = _context.Chapters.Include(c => c.Novel).FirstOrDefault(c => c.Id == chapter.Id);
            if (existing == null) return NotFound();

            if (CurrentRole() != "Author" || existing.Novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Read", new { id = chapter.Id });

            if (ModelState.IsValid)
            {
                existing.Title = chapter.Title;
                existing.ChapterNumber = chapter.ChapterNumber;
                existing.Content = chapter.Content;
                _context.SaveChanges();
                return RedirectToAction("Read", new { id = chapter.Id });
            }
            return View(chapter);
        }

        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var chapter = _context.Chapters.Include(c => c.Novel).FirstOrDefault(c => c.Id == id);
            if (chapter == null) return NotFound();

            if (CurrentRole() != "Author" || chapter.Novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Read", new { id });

            return View(chapter);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var chapter = _context.Chapters.Include(c => c.Novel).FirstOrDefault(c => c.Id == id);
            if (chapter == null) return NotFound();

            if (CurrentRole() != "Author" || chapter.Novel.AuthorId != CurrentAuthorId())
                return RedirectToAction("Index", "Home");

            int novelId = chapter.NovelId;
            _context.Chapters.Remove(chapter);
            _context.SaveChanges();
            return RedirectToAction("Details", "Novel", new { id = novelId });
        }
    }
}