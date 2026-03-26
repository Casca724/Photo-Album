using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Photo_Album.Models;
using Photo_Album.Areas.Identity.Data;
using System.Security.Claims;

namespace Photo_Album.Controllers
{
    public class AlbumController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlbumController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ INDEX (с search + session)
        public IActionResult Index(string search)
        {
            var albums = _context.Albums.ToList();

            if (!string.IsNullOrEmpty(search))
            {
                albums = albums.Where(a => a.Title.Contains(search)).ToList();
                HttpContext.Session.SetString("search", search);
            }
            else
            {
                var saved = HttpContext.Session.GetString("search");

                if (!string.IsNullOrEmpty(saved))
                {
                    albums = albums.Where(a => a.Title.Contains(saved)).ToList();
                }
            }

            return View(albums);
        }

       
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

       
        [Authorize]
        [HttpPost]
        public IActionResult Create(Album album)
        {
            if (!ModelState.IsValid)
            {
                return View(album);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            album.CreatedByUserId = userId;
            album.CreatedAt = DateTime.Now;

            _context.Albums.Add(album);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

       
        [Authorize]
        public IActionResult Delete(int id)
        {
            var album = _context.Albums.FirstOrDefault(a => a.Id == id);

            if (album == null)
                return NotFound();

            return View(album);
        }

        
        [Authorize]
        [HttpPost]
        public IActionResult Delete(Album album)
        {
            var db = _context.Albums.Find(album.Id);

            if (db != null)
            {
                _context.Albums.Remove(db);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}