using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovelSiteMVC.Data;
using NovelSiteMVC.Models;

namespace NovelSiteMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

       

        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("Username") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _context.Users.FirstOrDefault(u => u.Username == model.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetInt32("UserId", user.Id);
            if (user.AuthorId.HasValue)
                HttpContext.Session.SetInt32("AuthorId", user.AuthorId.Value);

            return RedirectToAction("Index", "Home");
        }


        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("Username") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (model.Role == "Author" && string.IsNullOrWhiteSpace(model.FullName))
            {
                ModelState.AddModelError("FullName", "Yazar için ad soyad zorunludur.");
                return View(model);
            }

            if (_context.Users.Any(u => u.Username == model.Username))
            {
                ModelState.AddModelError(nameof(model.Username), "Bu kullanıcı adı zaten alınmış.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role
            };

            if (model.Role == "Author")
            {
                var author = new Author
                {
                    FullName = model.FullName!,
                    Bio = model.Bio ?? string.Empty
                };
                _context.Authors.Add(author);
                _context.SaveChanges();
                user.AuthorId = author.Id;
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        public IActionResult Profile()
        {
            var username = HttpContext.Session.GetString("Username");
            if (username == null)
                return RedirectToAction("Login");

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = _context.Users
                .Include(u => u.Author)
                .FirstOrDefault(u => u.Id == userId);

            if (user == null)
                return RedirectToAction("Login");

            var vm = new ProfileViewModel
            {
                Username = user.Username,
                Role = user.Role,
                FullName = user.Author?.FullName,
                Bio = user.Author?.Bio
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Profile(ProfileViewModel model)
        {
            var username = HttpContext.Session.GetString("Username");
            if (username == null)
                return RedirectToAction("Login");

            if (string.IsNullOrWhiteSpace(model.NewPassword))
            {
                ModelState.Remove("NewPassword");
                ModelState.Remove("ConfirmPassword");
            }

            if (!ModelState.IsValid)
            {
                model.Username = username;
                model.Role = HttpContext.Session.GetString("Role") ?? "Reader";
                return View(model);
            }

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = _context.Users
                .Include(u => u.Author)
                .FirstOrDefault(u => u.Id == userId);

            if (user == null)
                return RedirectToAction("Login");

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            }

            if (user.Role == "Author" && user.Author != null)
            {
                user.Author.FullName = model.FullName ?? user.Author.FullName;
                user.Author.Bio = model.Bio ?? string.Empty;
            }

            _context.SaveChanges();

            TempData["Success"] = "Profiliniz başarıyla güncellendi.";
            return RedirectToAction("Profile");
        }
    }
}