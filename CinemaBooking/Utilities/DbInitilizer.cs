using CinemaBooking.DataAccess;
using CinemaBooking.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Utilities;

public class DbInitializer : IDbInitilizer
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public readonly RoleManager<IdentityRole> _roleManager;

    public DbInitializer(ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task InitializeAsync()
    {
        // update-database
        if (_context.Database.GetPendingMigrations().Any())
        {
            _context.Database.Migrate();
        }

        // Insert roles
        if (!await _roleManager.Roles.AnyAsync())
        {
            await _roleManager.CreateAsync(new(RoleConstrants.CUSTOMER_ROLE));
            await _roleManager.CreateAsync(new(RoleConstrants.EMPLOYEE_ROLE));
            await _roleManager.CreateAsync(new(RoleConstrants.SUPERVISOR_ROLE));
            await _roleManager.CreateAsync(new(RoleConstrants.ADMIN_ROLE));
            await _roleManager.CreateAsync(new(RoleConstrants.SUPERADMIN_ROLE));


            // Insert super admin account
            var user = new ApplicationUser()
            {
                UserName = "SuperAdmin",
                Email = "SuperAdmin@eraasoft.com",
                FirstName = "Super",
                LastName = "Admin",
                EmailConfirmed = true
            };

            await _userManager.CreateAsync(user, "Admin123*");

            await _userManager.AddToRoleAsync(user, RoleConstrants.SUPERADMIN_ROLE);
        }

    }

    public Task InitializerAsync()
    {
        return InitializeAsync();
    }
}