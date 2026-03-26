using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Photo_Album.Models;
using Photo_Album.Areas.Identity.Data;
using System.Security.Claims;

namespace Photo_Album.Controllers
{
    public class PhotoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PhotoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? albumId)
        {
            var photos = _context.Photos.Include(p => p.Album).ToList();

            if (albumId != null)
            {
                photos = photos.Where(p => p.AlbumId == albumId).ToList();
            }

            var vm = new PhotoViewModel
            {
                Photos = photos,
                Albums = _context.Albums.ToList()
            };

            return View(vm);
        }

        [Authorize]
        public IActionResult Create()
        {
            ViewBag.Albums = _context.Albums.ToList();
            return View();
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(Photo photo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Albums = _context.Albums.ToList();
                return View(photo);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            photo.CreatedByUserId = userId;
            photo.UploadedAt = DateTime.Now;

            _context.Photos.Add(photo);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}