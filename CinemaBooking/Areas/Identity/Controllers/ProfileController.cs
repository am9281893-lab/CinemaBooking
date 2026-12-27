using CinemaBooking.Models;
using CinemaBooking.Utilities;
using CinemaBooking.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Areas.Identity.Controllers;

[Area(AreaConstrants.IDENTITY_AREA)]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        return View(new ProfileVM()
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserName = user.UserName,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            Address = user.Address
        });
    }

    public async Task<IActionResult> UpdateInfo(ProfileVM profileVM)
    {
        if (!ModelState.IsValid)
            return View("Index",profileVM);

        var user = await _userManager.GetUserAsync(User);
        if(user is null) return NotFound();

        user.PhoneNumber = profileVM.PhoneNumber;
        user.Address = profileVM.Address;

        await _userManager.UpdateAsync(user);

        return RedirectToAction(nameof(Index));
    }
}
