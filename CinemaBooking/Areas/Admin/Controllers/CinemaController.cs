using CinemaBooking.DataAccess;
using CinemaBooking.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CinemaController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. Read
        public async Task<IActionResult> Index()
        {
            var cinemas = await _context.Cinemas.AsNoTracking().ToListAsync();
            return View(cinemas);
        }

        // 2. Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cinema cinema, IFormFile? logoFile)
        {
            ModelState.Remove("CinemaLogo");

            if (!ModelState.IsValid)
            {
                return View(cinema);
            }

            if (logoFile != null && logoFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cinemas");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(fileStream);
                }

                cinema.CinemaLogo = uniqueFileName;
            }
            else
            {
                cinema.CinemaLogo = "default-cinema.png";
            }

            await _context.Cinemas.AddAsync(cinema);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cinema added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // 3. Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cinema = await _context.Cinemas.FindAsync(id);
            if (cinema == null)
            {
                return NotFound();
            }
            return View(cinema);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Cinema cinema, IFormFile? logoFile)
        {
            ModelState.Remove("CinemaLogo");

            if (!ModelState.IsValid)
            {
                return View(cinema);
            }

            var existingCinema = await _context.Cinemas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == cinema.Id);
            if (existingCinema == null)
            {
                return NotFound();
            }

            if (logoFile != null && logoFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cinemas");
                Directory.CreateDirectory(uploadsFolder);

                // حذف الصورة القديمة لو موجودة
                if (!string.IsNullOrEmpty(existingCinema.CinemaLogo) && existingCinema.CinemaLogo != "default-cinema.png")
                {
                    string oldFilePath = Path.Combine(uploadsFolder, existingCinema.CinemaLogo);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
                string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(fileStream);
                }

                cinema.CinemaLogo = uniqueFileName;
            }
            else
            {
                cinema.CinemaLogo = existingCinema.CinemaLogo;
            }

            _context.Cinemas.Update(cinema);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cinema updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // 4. Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var cinema = await _context.Cinemas.FindAsync(id);
            if (cinema == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(cinema.CinemaLogo) && cinema.CinemaLogo != "default-cinema.png")
            {
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cinemas", cinema.CinemaLogo);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Cinemas.Remove(cinema);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cinema deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}