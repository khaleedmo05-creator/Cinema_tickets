using Cinema_tickets.Models;

namespace Cinema_tickets.ViewModel
{
    public class MovieVM
    {
        public Movie Movie { get; set; }

        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<Cinema> Cinemas { get; set; } = new List<Cinema>();
        public IEnumerable<Actors> Actors { get; set; } = new List<Actors>();

        public List<string> SupImages { get; set; } = new();
    }
}
