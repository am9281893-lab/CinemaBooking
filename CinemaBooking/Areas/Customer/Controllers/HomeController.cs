using CinemaBooking.Models;
using CinemaBooking.Repositories.IRepositories;
using CinemaBooking.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Areas.Customer.Controllers;

[Area(AreaConstrants.CUSTOMER_AREA)]
public class HomeController : Controller
{
    private readonly IRepository<Movie> _movieRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<Cinema> _cinemaRepository;

    public HomeController(
        IRepository<Movie> movieRepository,
        IRepository<Category> categoryRepository,
        IRepository<Cinema> cinemaRepository)
    {
        _movieRepository = movieRepository;
        _categoryRepository = categoryRepository;
        _cinemaRepository = cinemaRepository;
    }

    public IActionResult Index(string? search, int? categoryId, int? cinemaId)
    {
        var movies = _movieRepository.Get(
            expression: null,
            includes: [m => m.Category, m => m.Cinema],
            isTracked: false
        );

        if (!string.IsNullOrWhiteSpace(search))
        {
            movies = movies.Where(m => m.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (categoryId.HasValue && categoryId > 0)
        {
            movies = movies.Where(m => m.CategoryId == categoryId.Value);
        }

        if (cinemaId.HasValue && cinemaId > 0)
        {
            movies = movies.Where(m => m.CinemaId == cinemaId.Value);
        }

        ViewBag.Categories = _categoryRepository.Get(expression: null, isTracked: false);
        ViewBag.Cinemas = _cinemaRepository.Get(expression: null, isTracked: false);
        ViewBag.Search = search;
        ViewBag.SelectedCategory = categoryId;
        ViewBag.SelectedCinema = cinemaId;

        return View(movies);
    }

    public IActionResult Details(int id)
    {
        var movie = _movieRepository.GetOne(
            expression: m => m.Id == id,
            includes: [m => m.Category, m => m.Cinema],
            isTracked: false
        );

        if (movie is null)
            return NotFound();

        return View(movie);
    }
}