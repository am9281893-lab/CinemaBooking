using CinemaBooking.Models;
using CinemaBooking.Repositories.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoryController : Controller
{
    private readonly IRepository<Category> _categoryRepo;

    public CategoryController(IRepository<Category> categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public IActionResult Index()
    {
        var categories = _categoryRepo.Get(expression: null, isTracked: false);
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Category());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(category);

        await _categoryRepo.CreateAsync(category, cancellationToken);
        await _categoryRepo.CommitAsync(cancellationToken);

        TempData["Success"] = "Category created successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var category = _categoryRepo.GetOne(c => c.Id == id);
        if (category == null)
        {
            TempData["Error"] = "Category not found!";
            return RedirectToAction(nameof(Index));
        }

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category category, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(category);

        _categoryRepo.Edit(category);
        await _categoryRepo.CommitAsync(cancellationToken);

        TempData["Success"] = "Category updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var category = _categoryRepo.GetOne(c => c.Id == id);
        if (category == null)
        {
            TempData["Error"] = "Category not found!";
            return RedirectToAction(nameof(Index));
        }

        _categoryRepo.Delete(category);
        await _categoryRepo.CommitAsync(cancellationToken);

        TempData["Success"] = "Category deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}
