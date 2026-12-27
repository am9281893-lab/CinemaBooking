using System.ComponentModel.DataAnnotations;

namespace CinemaBooking.ViewModels;

public class ValidateOTPVM
{
    [Required]
    public string OTP { get; set; } = string.Empty;

}

