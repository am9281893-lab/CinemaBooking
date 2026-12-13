using CinemaBooking.DataAccess;
using CinemaBooking.Models;
using CinemaBooking.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        private async Task PopulateDropdownsAsync(MovieVM vm)
        {
            vm.Categories = await _context.Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            vm.Cinemas = await _context.Cinemas
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            vm.Actors = await _context.Actors
                .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.FirstName + " " + a.LastName })
                .ToListAsync();
        }

        // 1. Index
        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .AsNoTracking()
                .ToListAsync();

            return View(movies);
        }

        // 2. Create (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new MovieVM();
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        // 2. Create (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieVM vm, IFormFile? mainImgFile, List<IFormFile>? subImgFiles)
        {
            ModelState.Remove("Movie.MainImg");
            ModelState.Remove("Movie.Category");
            ModelState.Remove("Movie.Cinema");
            ModelState.Remove("Movie.MovieActors");
            ModelState.Remove("Movie.MovieSubImgs");

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(vm);
                return View(vm);
            }

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "movies");
            Directory.CreateDirectory(uploadsFolder);

            if (mainImgFile != null && mainImgFile.Length > 0)
            {
                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(mainImgFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await mainImgFile.CopyToAsync(stream);
                }
                vm.Movie.MainImg = uniqueFileName;
            }
            else
            {
                vm.Movie.MainImg = "default-movie.png";
            }

            await _context.Movies.AddAsync(vm.Movie);
            await _context.SaveChangesAsync();

            if (subImgFiles != null && subImgFiles.Count > 0)
            {
                foreach (var file in subImgFiles)
                {
                    if (file.Length > 0)
                    {
                        string subFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        string subFilePath = Path.Combine(uploadsFolder, subFileName);
                        using (var stream = new FileStream(subFilePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        await _context.MovieSubImgs.AddAsync(new MovieSubImg
                        {
                            MovieId = vm.Movie.Id,
                            Img = subFileName
                        });
                    }
                }
            }

            if (vm.SelectedActorIds != null && vm.SelectedActorIds.Any())
            {
                foreach (var actorId in vm.SelectedActorIds.Distinct())
                {
                    await _context.MovieActors.AddAsync(new MovieActor
                    {
                        MovieId = vm.Movie.Id,
                        ActorId = actorId
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Movie created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // 3. Edit (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.MovieSubImgs)
                .Include(m => m.MovieActors)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            var vm = new MovieVM
            {
                Movie = movie,
                SelectedActorIds = movie.MovieActors.Select(ma => ma.ActorId).ToList()
            };

            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        // 3. Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MovieVM vm, IFormFile? mainImgFile, List<IFormFile>? subImgFiles)
        {
            ModelState.Remove("Movie.MainImg");
            ModelState.Remove("Movie.Category");
            ModelState.Remove("Movie.Cinema");
            ModelState.Remove("Movie.MovieActors");
            ModelState.Remove("Movie.MovieSubImgs");

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(vm);
                return View(vm);
            }

            var existingMovie = await _context.Movies
                .Include(m => m.MovieActors)
                .FirstOrDefaultAsync(m => m.Id == vm.Movie.Id);

            if (existingMovie == null) return NotFound();

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "movies");
            Directory.CreateDirectory(uploadsFolder);

            existingMovie.Name = vm.Movie.Name;
            existingMovie.Description = vm.Movie.Description;
            existingMovie.Price = vm.Movie.Price;
            existingMovie.StartDate = vm.Movie.StartDate;
            existingMovie.EndDate = vm.Movie.EndDate;
            existingMovie.Status = vm.Movie.Status;
            existingMovie.Traffic = vm.Movie.Traffic;
            existingMovie.CategoryId = vm.Movie.CategoryId;
            existingMovie.CinemaId = vm.Movie.CinemaId;

            if (mainImgFile != null && mainImgFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(existingMovie.MainImg) && existingMovie.MainImg != "default-movie.png")
                {
                    string oldPath = Path.Combine(uploadsFolder, existingMovie.MainImg);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(mainImgFile.FileName);
                string newPath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var stream = new FileStream(newPath, FileMode.Create))
                {
                    await mainImgFile.CopyToAsync(stream);
                }
                existingMovie.MainImg = uniqueFileName;
            }

            if (subImgFiles != null && subImgFiles.Count > 0)
            {
                foreach (var file in subImgFiles)
                {
                    if (file.Length > 0)
                    {
                        string subFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        string subFilePath = Path.Combine(uploadsFolder, subFileName);
                        using (var stream = new FileStream(subFilePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        await _context.MovieSubImgs.AddAsync(new MovieSubImg
                        {
                            MovieId = existingMovie.Id,
                            Img = subFileName
                        });
                    }
                }
            }

            _context.MovieActors.RemoveRange(existingMovie.MovieActors);
            if (vm.SelectedActorIds != null && vm.SelectedActorIds.Any())
            {
                foreach (var actorId in vm.SelectedActorIds.Distinct())
                {
                    await _context.MovieActors.AddAsync(new MovieActor
                    {
                        MovieId = existingMovie.Id,
                        ActorId = actorId
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Movie updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // 4. Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.MovieSubImgs)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "movies");

            if (!string.IsNullOrEmpty(movie.MainImg) && movie.MainImg != "default-movie.png")
            {
                string mainPath = Path.Combine(uploadsFolder, movie.MainImg);
                if (System.IO.File.Exists(mainPath)) System.IO.File.Delete(mainPath);
            }

            foreach (var sub in movie.MovieSubImgs)
            {
                string subPath = Path.Combine(uploadsFolder, sub.Img);
                if (System.IO.File.Exists(subPath)) System.IO.File.Delete(subPath);
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Movie deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}