namespace CinemaBooking.Models;

public class ApplicationUserOTP
{
    public int Id { get; set; }
    public string OTP { get; set; } = string.Empty;
    public DateTime CreateAt { get; set; } = DateTime.Now;
    public DateTime ExpiredAt { get; set; } = DateTime.Now.AddMinutes(10);
    public bool IsUsed { get; set; } = false;
    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser ApplicationUser { get; set; } = null;
}

