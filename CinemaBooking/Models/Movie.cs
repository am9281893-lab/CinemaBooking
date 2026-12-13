using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaBooking.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Movie name is required")]
    [MinLength(2)]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(1, 10000, ErrorMessage = "Price must be between 1 and 10,000")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public string? MainImg { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    public DateTime EndDate { get; set; }

    public bool Status { get; set; } = true;

    public int Traffic { get; set; } = 0;

    [Required(ErrorMessage = "Please select a category")]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Required(ErrorMessage = "Please select a cinema")]
    public int CinemaId { get; set; }
    public Cinema Cinema { get; set; } = null!;

    public ICollection<MovieSubImg> MovieSubImgs { get; set; } = new List<MovieSubImg>();
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();










}
