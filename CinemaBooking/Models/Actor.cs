using System.ComponentModel.DataAnnotations;

namespace CinemaBooking.Models;

public class Actor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [MinLength(2)]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [MinLength(2)]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Bio { get; set; }

    public string? ProfilePicture { get; set; }

    public string? News { get; set; }

    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
