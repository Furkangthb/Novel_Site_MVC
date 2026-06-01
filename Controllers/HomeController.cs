using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovelSiteMVC.Data;
using NovelSiteMVC.Models;
using System.Diagnostics;

namespace NovelSiteMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var novels = _context.Novels
                .Include(n => n.Author)
                .Include(n => n.Chapters)
                .Include(n => n.Reviews)
                .OrderByDescending(n => n.CreatedAt)
                .Take(6)
                .ToList();

            return View(novels);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}