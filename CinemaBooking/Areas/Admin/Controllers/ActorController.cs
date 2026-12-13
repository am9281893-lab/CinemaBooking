using CinemaBooking.DataAccess;
using CinemaBooking.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ActorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ActorController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. Read
        public async Task<IActionResult> Index()
        {
            var actors = await _context.Actors.AsNoTracking().ToListAsync();
            return View(actors);
        }

        // 2. Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Actor actor, IFormFile? profileFile)
        {
            ModelState.Remove("ProfilePicture");

            if (!ModelState.IsValid)
            {
                return View(actor);
            }

            if (profileFile != null && profileFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "actors");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(profileFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await profileFile.CopyToAsync(fileStream);
                }

                actor.ProfilePicture = uniqueFileName;
            }
            else
            {
                actor.ProfilePicture = "default-actor.png";
            }

            await _context.Actors.AddAsync(actor);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Actor added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // 3. Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor == null)
            {
                return NotFound();
            }
            return View(actor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Actor actor, IFormFile? profileFile)
        {
            ModelState.Remove("ProfilePicture");

            if (!ModelState.IsValid)
            {
                return View(actor);
            }

            var existingActor = await _context.Actors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == actor.Id);
            if (existingActor == null)
            {
                return NotFound();
            }

            if (profileFile != null && profileFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "actors");
                Directory.CreateDirectory(uploadsFolder);

                if (!string.IsNullOrEmpty(existingActor.ProfilePicture) && existingActor.ProfilePicture != "default-actor.png")
                {
                    string oldFilePath = Path.Combine(uploadsFolder, existingActor.ProfilePicture);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(profileFile.FileName);
                string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                {
                    await profileFile.CopyToAsync(fileStream);
                }

                actor.ProfilePicture = uniqueFileName;
            }
            else
            {
                actor.ProfilePicture = existingActor.ProfilePicture;
            }

            _context.Actors.Update(actor);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Actor updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // 4. Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(actor.ProfilePicture) && actor.ProfilePicture != "default-actor.png")
            {
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "actors", actor.ProfilePicture);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Actor deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}