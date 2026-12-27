using System.ComponentModel.DataAnnotations;

namespace CinemaBooking.ViewModels;

public class ForgetPasswordVM
{
    [Required]
    public string UserNameOrEmail { get; set; } = string.Empty;

}
