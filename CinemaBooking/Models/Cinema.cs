using System.ComponentModel.DataAnnotations;

namespace CinemaBooking.Models;

public class Cinema
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Cinema name is required")]
    [MinLength(3)]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    public string? CinemaLogo { get; set; }

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
