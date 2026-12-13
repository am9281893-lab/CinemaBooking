using System.ComponentModel.DataAnnotations;

namespace CinemaBooking.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required")]
    [MinLength(3, ErrorMessage = "Minimum length is 3 characters")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool Status { get; set; } = true;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
