using CinemaBooking.Models;
using CinemaBooking.Repositories.IRepositories;
using CinemaBooking.Utilities;
using CinemaBooking.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Areas.Identity.Controllers;

[Area(AreaConstrants.IDENTITY_AREA)]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailSender _emailSender;
    private readonly IRepository<ApplicationUserOTP> _applicationUserOTPRepository;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender, IRepository<ApplicationUserOTP> applicationUserOTPRepository) // UserStore<ApplicationUser>
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
        _applicationUserOTPRepository = applicationUserOTPRepository;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVM registerVM)
    {
        if (!ModelState.IsValid)
            return View(registerVM);

        var user = new ApplicationUser()
        {
            FirstName = registerVM.FirstName,
            LastName = registerVM.LastName,
            UserName = registerVM.UserName,
            Email = registerVM.Email,
            Address = registerVM.Address
        };

        // create service
        var result = await _userManager.CreateAsync(user, registerVM.Password);

        if (!result.Succeeded)
        {
            foreach (var item in result.Errors)
                ModelState.AddModelError(string.Empty, item.Description);

            return View(registerVM);
        }

        // send confirmation msg
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var link = Url.Action(nameof(Confirm), "Account", new { area = "identity", id = user.Id, token = token }, Request.Scheme);

        await _emailSender.SendEmailAsync(registerVM.Email, "Confirm your account", $"please confirm your account by clicking <a href='{link}'>here</a>");

        // add user to role
        await _userManager.AddToRoleAsync(user, RoleConstrants.CUSTOMER_ROLE);

        return RedirectToAction(nameof(Login));
    }

    public async Task<IActionResult> Confirm(string id, string token)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
        {
            foreach (var item in result.Errors)
                ModelState.AddModelError(string.Empty, item.Description);
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login(string? ReturnUrl = null)
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM loginVM, string? ReturnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(loginVM);

        var user = await _userManager.FindByNameAsync(loginVM.UserNameOrEmail) ?? await _userManager.FindByEmailAsync(loginVM.UserNameOrEmail);

        if (user is null)
        {
            ModelState.AddModelError("UserNameOrEmail", "Invalid User Name or Email!!");
            ModelState.AddModelError("Password", "Invalid Password");

            return View(loginVM);
        }

        var result = await _userManager.CheckPasswordAsync(user, loginVM.Password);
        if (!result)
        {
            ModelState.AddModelError("UserNameOrEmail", "Invalid User Name or Email!!");
            ModelState.AddModelError("Password", "Invalid Password");

            return View(loginVM);
        }

        if (!user.LockoutEnabled)
        {
            ModelState.AddModelError("UserNameOrEmail", $"You are blocked till {user.LockoutEnd}");
            return View(loginVM);
        }

        await _signInManager.SignInAsync(user, isPersistent: loginVM.RememberMe);

        //if ReturnUrl is not null
        //redirct to the same link

        return RedirectToAction("Index", "Home", new { area = "Customer" });
    }

    [HttpGet]
    public IActionResult ForgetPassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ForgetPassword(ForgetPasswordVM forgetPasswordVM)
    {
        if (!ModelState.IsValid)
            return View(forgetPasswordVM);

        var user = await _userManager.FindByEmailAsync(forgetPasswordVM.UserNameOrEmail) ?? await _userManager.FindByNameAsync(forgetPasswordVM.UserNameOrEmail);
        if (user is null)
        {
            ModelState.AddModelError("UserNameOrEmail", "Invalid account");
            return View(forgetPasswordVM);
        }

        var otp = new Random().Next(100000, 999999);
        //var otp = Guid.NewGuid().ToString().Substring(0, 7); // another way

        await _emailSender.SendEmailAsync(user.Email!, "Reset your password", $"use this otp: {otp} to reset your account");

        var otpCount =  _applicationUserOTPRepository.Get(e => e.ApplicationUserId == user.Id
        && e.CreateAt >= DateTime.Now.AddHours(-24)).ToList().Count();

        if (otpCount > 5)
        {
            ModelState.AddModelError("UserNameOrEmail", "To many attempt, please try again later");
            return View(forgetPasswordVM);
        }

        await _applicationUserOTPRepository.CreateAsync(new()
        {
            OTP = otp.ToString(),
            ApplicationUserId = user.Id
        });
        await _applicationUserOTPRepository.CommitAsync();

        Response.Cookies.Append("user_name", user.UserName!);

        return RedirectToAction(nameof(ValidateOTP));
    }

    [HttpGet]
    public IActionResult ValidateOTP()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ValidateOTP(ValidateOTPVM validateOTPVM)
    {
        if (!ModelState.IsValid)
            return View(validateOTPVM);

        var userName = Request.Cookies["user_name"];
        if (userName is null) return NotFound();

        var user = await _userManager.FindByNameAsync(userName);
        if (user is null) return NotFound();

        var otps = _applicationUserOTPRepository.Get(e => e.ApplicationUserId == user.Id && !e.IsUsed && e.ExpiredAt >= DateTime.Now);

        if (otps is not null && otps.Any())
        {
            if (validateOTPVM.OTP == otps.OrderByDescending(e => e.CreateAt).FirstOrDefault().OTP)
            {
                return RedirectToAction(nameof(ChangePassword));
            }
        }

        //int triesCount = 0;
        //Response.Cookies.Append("triesCount", triesCount.ToString());

        ModelState.AddModelError("otp", "invalid otp");
        return View(validateOTPVM);
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordVM changePasswordVM)
    {
        var userName = Request.Cookies["user_name"];
        if (userName is null) return NotFound();

        var user = await _userManager.FindByNameAsync(userName);
        if (user is null) return NotFound();

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, changePasswordVM.Password);

        if (!result.Succeeded)
        {
            foreach (var item in result.Errors)
                ModelState.AddModelError(string.Empty, item.Description);
        }

        return RedirectToAction(nameof(Login));
    }

    public async Task<IActionResult> LogOut()
    {
        await _signInManager.SignOutAsync();

        TempData["success_notification"] = "Sign out successfully";

        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    // External login
    // login google
    // login Facebook
}
