using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovelSiteMVC.Data;
using NovelSiteMVC.Models;

namespace NovelSiteMVC.Controllers
{
    public class AuthorController : Controller
    {
        private readonly AppDbContext _context;

        public AuthorController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var authors = _context.Authors
                .Include(a => a.Novels)
                .ToList();
            return View(authors);
        }

        public IActionResult Details(int id)
        {
            var author = _context.Authors
                .Include(a => a.Novels)
                .ThenInclude(n => n.Chapters)
                .Include(a => a.Novels)
                .ThenInclude(n => n.Reviews)
                .FirstOrDefault(a => a.Id == id);

            if (author == null) return NotFound();
            return View(author);
        }
    }
}