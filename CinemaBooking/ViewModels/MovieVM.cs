using CinemaBooking.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaBooking.ViewModels
{
    public class MovieVM
    {
        public Movie Movie { get; set; } = new Movie
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddMonths(1),
            Status = true
        };

        public List<int> SelectedActorIds { get; set; } = new List<int>();

        public IEnumerable<SelectListItem>? Categories { get; set; }
        public IEnumerable<SelectListItem>? Cinemas { get; set; }
        public IEnumerable<SelectListItem>? Actors { get; set; }
    }
}